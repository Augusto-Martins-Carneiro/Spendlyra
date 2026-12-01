// Funções usadas pelas duas telas.

const RECEITA = 1;
const DESPESA = 2;

function dinheiro(valor) {
  return Number(valor).toLocaleString("pt-BR", {
    style: "currency",
    currency: "BRL"
  });
}

function dataCurta(iso) {
  // A API manda "2026-09-10T00:00:00". Só os 10 primeiros caracteres
  // já são a data, e cortar evita problema de fuso horário.
  const partes = iso.substring(0, 10).split("-");
  const ano = partes[0];
  const mes = partes[1];
  const dia = partes[2];

  return dia + "/" + mes + "/" + ano;
}

function avisar(texto, tipo) {
  const caixa = document.getElementById("aviso");
  caixa.textContent = texto;
  caixa.className = "aviso " + tipo;
  caixa.hidden = false;

  if (tipo === "ok") {
    setTimeout(() => { caixa.hidden = true; }, 3500);
  }
}

function escapar(texto) {
  const caixa = document.createElement("div");
  caixa.textContent = texto;
  return caixa.innerHTML;
}
