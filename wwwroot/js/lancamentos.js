// Tela de lançamentos: o CRUD completo da API numa página.

const form = document.getElementById("formulario");
const campoId = document.getElementById("id");
const campoDescricao = document.getElementById("descricao");
const campoValor = document.getElementById("valor");
const campoTipo = document.getElementById("tipo");
const campoData = document.getElementById("data");
const campoCategoria = document.getElementById("categoria");
const campoConta = document.getElementById("conta");
const btnSalvar = document.getElementById("salvar");
const btnCancelar = document.getElementById("cancelar");
const titulo = document.getElementById("titulo");

let categorias = [];
let contas = [];

async function iniciar() {
  try {
    categorias = await apiCategorias();
    contas = await apiContas();

    preencherSelect(campoCategoria, categorias);
    preencherSelect(campoConta, contas);

    await recarregar();
  } catch (erro) {
    avisar("Não foi possível falar com a API: " + erro.message, "erro");
  }
}

function preencherSelect(select, lista) {
  select.innerHTML = "";

  for (const item of lista) {
    const opcao = document.createElement("option");
    opcao.value = item.id;
    opcao.textContent = item.name;
    select.appendChild(opcao);
  }
}

async function recarregar() {
  const lancamentos = await apiLancamentos();
  const corpo = document.getElementById("tabela");

  corpo.innerHTML = "";
  document.getElementById("vazio").hidden = lancamentos.length > 0;

  for (const l of lancamentos.slice().reverse()) {
    const receita = l.type === RECEITA;

    corpo.innerHTML += `
      <tr>
        <td>${l.id}</td>
        <td>${dataCurta(l.date)}</td>
        <td>${escapar(l.description)}</td>
        <td>${escapar(nomeDe(categorias, l.categoryId))}</td>
        <td>${escapar(nomeDe(contas, l.accountId))}</td>
        <td><span class="etiqueta ${receita ? "receita" : "despesa"}">
          ${receita ? "Receita" : "Despesa"}
        </span></td>
        <td class="num ${receita ? "entrada" : "saida"}">
          ${receita ? "+" : "−"} ${dinheiro(l.amount)}
        </td>
        <td class="acoes">
          <button class="secundario mini" data-editar="${l.id}">Editar</button>
          <button class="perigo mini" data-excluir="${l.id}">Excluir</button>
        </td>
      </tr>`;
  }
}

function nomeDe(lista, id) {
  for (const item of lista) {
    if (item.id === id) {
      return item.name;
    }
  }
  return "(removida)";
}

// ---------- salvar: POST se não tem id, PUT se tem ----------
form.addEventListener("submit", async (evento) => {
  evento.preventDefault();

  const dados = {
    description: campoDescricao.value.trim(),
    amount: Number(campoValor.value),
    type: Number(campoTipo.value),
    categoryId: Number(campoCategoria.value),
    accountId: Number(campoConta.value)
  };

  // Sem data preenchida, a API assume hoje — então nem mandamos.
  if (campoData.value) {
    dados.date = campoData.value + "T00:00:00";
  }

  try {
    if (campoId.value) {
      await apiAtualizar(campoId.value, dados);
      avisar("Lançamento alterado.", "ok");
    } else {
      await apiCriar(dados);
      avisar("Lançamento criado.", "ok");
    }

    limpar();
    await recarregar();
  } catch (erro) {
    // Aqui chega a mensagem que o Service devolveu, por exemplo
    // "Amount must be greater than zero."
    avisar(erro.message, "erro");
  }
});

// ---------- editar e excluir ----------
document.getElementById("tabela").addEventListener("click", async (evento) => {
  const botao = evento.target;

  if (botao.dataset.editar) {
    const lancamento = await apiLancamento(botao.dataset.editar);
    entrarEmEdicao(lancamento);
    return;
  }

  if (botao.dataset.excluir) {
    if (!confirm("Excluir este lançamento?")) {
      return;
    }

    try {
      await apiExcluir(botao.dataset.excluir);
      avisar("Lançamento excluído.", "ok");
      await recarregar();
    } catch (erro) {
      avisar(erro.message, "erro");
    }
  }
});

function entrarEmEdicao(l) {
  campoId.value = l.id;
  campoDescricao.value = l.description;
  campoValor.value = l.amount;
  campoTipo.value = l.type;
  campoData.value = l.date.substring(0, 10);
  campoCategoria.value = l.categoryId;
  campoConta.value = l.accountId;

  titulo.textContent = "Editando lançamento #" + l.id;
  btnSalvar.textContent = "Atualizar";
  btnCancelar.hidden = false;

  window.scrollTo({ top: 0, behavior: "smooth" });
}

btnCancelar.addEventListener("click", limpar);

function limpar() {
  form.reset();
  campoId.value = "";
  titulo.textContent = "Novo lançamento";
  btnSalvar.textContent = "Salvar";
  btnCancelar.hidden = true;
}

iniciar();
