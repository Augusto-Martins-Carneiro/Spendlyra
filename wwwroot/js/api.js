// Todas as chamadas à nossa API ficam aqui, num lugar só.
// A tela não dá fetch direto — ela chama estas funções.
// É a mesma ideia das camadas do backend: quem desenha a tela não
// precisa saber como se fala com o servidor.

// Vazio porque a tela é servida pela própria API: o navegador já
// está no http://localhost:5199, então "/accounts" basta.
const API_URL = "";

// Faz a chamada e trata a resposta. Todas as funções abaixo passam
// por aqui, para não repetir o tratamento de erro seis vezes.
async function pedir(caminho, opcoes) {
  const resposta = await fetch(API_URL + caminho, opcoes);

  // 204 (No Content) não tem corpo para ler.
  if (resposta.status === 204) {
    return null;
  }

  const corpo = await resposta.json();

  if (!resposta.ok) {
    // A API devolve { "message": "..." } nos erros de regra.
    throw new Error(corpo.message || "Erro HTTP " + resposta.status);
  }

  return corpo;
}

function comJson(metodo, dados) {
  return {
    method: metodo,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(dados)
  };
}

// ---------- contas ----------
async function apiContas() {
  return pedir("/accounts");
}

async function apiConta(id) {
  return pedir("/accounts/" + id);
}

async function apiSaldo(id) {
  return pedir("/accounts/" + id + "/balance");
}

async function apiCriarConta(dados) {
  return pedir("/accounts", comJson("POST", dados));
}

async function apiAtualizarConta(id, dados) {
  return pedir("/accounts/" + id, comJson("PUT", dados));
}

async function apiExcluirConta(id) {
  return pedir("/accounts/" + id, { method: "DELETE" });
}

// ---------- categorias ----------
async function apiCategorias() {
  return pedir("/categories");
}

async function apiCategoria(id) {
  return pedir("/categories/" + id);
}

async function apiOrcamento(id, ano, mes) {
  return pedir("/categories/" + id + "/budget/" + ano + "/" + mes);
}

async function apiCriarCategoria(dados) {
  return pedir("/categories", comJson("POST", dados));
}

async function apiAtualizarCategoria(id, dados) {
  return pedir("/categories/" + id, comJson("PUT", dados));
}

async function apiExcluirCategoria(id) {
  return pedir("/categories/" + id, { method: "DELETE" });
}

// ---------- lançamentos ----------
async function apiLancamentos() {
  return pedir("/transactions");
}

async function apiLancamento(id) {
  return pedir("/transactions/" + id);
}

async function apiCriar(dados) {
  return pedir("/transactions", comJson("POST", dados));
}

async function apiAtualizar(id, dados) {
  return pedir("/transactions/" + id, comJson("PUT", dados));
}

async function apiExcluir(id) {
  return pedir("/transactions/" + id, { method: "DELETE" });
}
