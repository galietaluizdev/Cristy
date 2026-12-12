import style from "./_consultaEditar.module.css";

import { useEffect, useState } from "react";
import { data, useLocation, useNavigate } from "react-router-dom";
import { Button, Form } from "react-bootstrap";

import { TopBar } from "../../../components/TopBar/TopBar";
import { BottomBar } from "../../../components/BottomBar/BottomBar";
import ConsultaAPI from "../../../services/ConsultaAPI";
import { obterAjudaData, obterErroData } from "../dataConsulta";

export function ConsultaEditar() {
  const location = useLocation();
  const navigate = useNavigate();

  const [carregando, setCarregando] = useState(true);
  const [salvando, setSalvando] = useState(false);

  const [id] = useState(location.state?.id);
  const [dataConsulta, setDataConsulta] = useState("");
  const [dataOriginal, setDataOriginal] = useState("");
  const [erroData, setErroData] = useState("");
  const [descricao, setDescricao] = useState("");

  // A data não entra aqui: "Salvar" fica disponível para mostrar o erro dela.
  const isFormValid = () => {
    return descricao.trim().length > 0;
  };

  const validarData = () => {
    const erro = obterErroData(dataConsulta, dataOriginal);
    setErroData(erro);
    return !erro;
  };

  const handleCancelar = () => {
    navigate("/consultas");
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validarData()) return;

    try {
      if (isFormValid()) {
        setSalvando(true);
        let consulta = {
          id,
          dataConsulta,
          descricao,
        };
        await ConsultaAPI.AtualizarAsync({id, dataConsulta, descricao});
        navigate("/consultas");
      }
    } catch (error) {
      console.error("Erro ao atualizar:", error);
    } finally {
      setSalvando(false);
    }
  };

  useEffect(() => {
    async function CarregarConsulta(id) {
      try {
        setCarregando(true);

        const consulta = await ConsultaAPI.BuscarPorIdAsync(id);
        if (consulta != null) {
          setDataConsulta(consulta.dataConsulta);
          setDataOriginal(consulta.dataConsulta);
          // Ao abrir, só a data futura gera mensagem: a antiga pode ser mantida.
          setErroData(
            obterErroData(consulta.dataConsulta, consulta.dataConsulta),
          );
          setDescricao(consulta.descricao);
        }
      } catch (error) {
        console.error("Erro ao buscar consulta:", error);
      } finally {
        setCarregando(false);
      }
    }
    CarregarConsulta(id);
  }, [id]);

  return (
    <BottomBar>
      <TopBar>
        <div className={style.pagina_conteudo}>
          <div className={style.cabecalho}>
            <h3 className={style.titulo}>Editar Consulta</h3>
          </div>
          {carregando ? (
            <div className={style.carregando}>Carregando consulta...</div>
          ) : (
            <div className={style.campo}>
              <Form className={style.formulario} onSubmit={handleSubmit}>
                <Form.Group controlId="formData" className="mb-3">
                  <Form.Label className={style.label}>
                    Data da Consulta
                  </Form.Label>
                  <Form.Control
                    type="date"
                    placeholder="Insira a data da consulta"
                    name="dataConsulta"
                    className={style.input}
                    value={dataConsulta}
                    disabled={salvando}
                    onChange={(e) => setDataConsulta(e.target.value)}
                    onBlur={validarData}
                    isInvalid={!!erroData}
                    aria-invalid={!!erroData}
                    aria-describedby={erroData ? "erroDataConsulta" : undefined}
                    autoFocus
                  />
                  <Form.Control.Feedback
                    type="invalid"
                    id="erroDataConsulta"
                    role="alert"
                  >
                    {erroData}
                  </Form.Control.Feedback>
                  <Form.Text className={style.orientacao}>
                    {obterAjudaData()}
                  </Form.Text>
                </Form.Group>
                <Form.Group controlId="formDescricao" className="mb-3">
                  <Form.Label className={style.label}>Descrição</Form.Label>
                  <Form.Control
                    type="textarea"
                    placeholder="Insira a descrição"
                    name="descricao"
                    className={style.input}
                    value={descricao}
                    disabled={salvando}
                    onChange={(e) => setDescricao(e.target.value)}
                    required
                  />
                  <Form.Text className={style.orientacao}>
                    Descrição sera usada para registro de historico do paciente
                  </Form.Text>
                </Form.Group>

                <div className={style.acoes}>
                  <Button
                    type="button"
                    variant="secondary"
                    className={style.botao_cancelar}
                    onClick={handleCancelar}
                    disabled={salvando}
                  >
                    Cancelar
                  </Button>

                  <Button
                    type="submit"
                    className={style.botao_salvar}
                    // No clique: com a data incompleta, o navegador pode barrar o envio.
                    onClick={validarData}
                    disabled={salvando || !isFormValid()}
                  >
                    {salvando ? "Salvando..." : "Salvar"}
                  </Button>
                </div>
              </Form>
            </div>
          )}
        </div>
      </TopBar>
    </BottomBar>
  );
}
