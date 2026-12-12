// Regra da data da consulta para as telas. A autoridade é a API (ConsultaAplicacao).
// Datas no formato do campo "date": AAAA-MM-DD.

const ANOS_RETROATIVOS = 5;

function obterHoje() {
  // O instante vem de new Date() para permitir simular a data no navegador.
  const partes = new Intl.DateTimeFormat("en-US", {
    timeZone: "America/Sao_Paulo",
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
  }).formatToParts(new Date());
  const parte = (tipo) => partes.find((p) => p.type === tipo).value;

  return `${parte("year")}-${parte("month")}-${parte("day")}`;
}

function obterLimite(hoje) {
  const [ano, mes, dia] = hoje.split("-");
  // 29/02 menos 5 anos nunca cai em ano bissexto: o limite é 28/02.
  const diaLimite = mes === "02" && dia === "29" ? "28" : dia;

  return `${Number(ano) - ANOS_RETROATIVOS}-${mes}-${diaLimite}`;
}

// Compara como número porque o campo aceita ano com mais de 4 dígitos.
const paraNumero = (data) => Number(data.replaceAll("-", ""));

const formatar = (data) => data.split("-").reverse().join("/");

export function obterAjudaData() {
  return `Informe uma data entre ${formatar(obterLimite(obterHoje()))} e hoje.`;
}

// Devolve a mensagem de erro da data, ou texto vazio se ela for válida.
// Na edição, a data original mantida dispensa só o limite inferior.
export function obterErroData(data, dataOriginal) {
  if (!data) return "Informe a data da consulta.";

  const hoje = obterHoje();
  const limite = obterLimite(hoje);

  if (paraNumero(data) > paraNumero(hoje))
    return "A data da consulta não pode ser futura.";

  if (data !== dataOriginal && paraNumero(data) < paraNumero(limite))
    return `A data da consulta não pode ser anterior a ${formatar(limite)}.`;

  return "";
}
