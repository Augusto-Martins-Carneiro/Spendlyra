// Tela de cadastros: o CRUD de contas e o de categorias.
// São dois blocos independentes, cada um com seu formulário e sua
// tabela, mas o funcionamento é o mesmo nos dois.

// ============ CONTAS ============

const formConta = document.getElementById("formConta");
const contaId = document.getElementById("contaId");
const contaNome = document.getElementById("contaNome");
const contaSaldo = document.getElementById("contaSaldo");
const contaSalvar = document.getElementById("contaSalvar");
const contaCancelar = document.getElementById("contaCancelar");

async function carregarContas() {
  const contas = await apiContas();
  const corpo = document.getElementById("tabelaContas");

  corpo.innerHTML = "";

  for (const conta of contas) {
    // O saldo atual é um endpoint à parte, porque é calculado.
    const saldo = await apiSaldo(conta.id);
    const negativo = saldo.balance < 0 ? "saida" : "";

    corpo.innerHTML +=
      "<tr>" +
        "<td>" + conta.id + "</td>" +
        "<td>" + escapar(conta.name) + "</td>" +
        "<td class='num'>" + dinheiro(conta.initialBalance) + "</td>" +
        "<td class='num " + negativo + "'>" + dinheiro(saldo.balance) + "</td>" +
        "<td class='acoes'>" +
          "<button class='secundario mini' data-editar-conta='" + conta.id + "'>Editar</button> " +
          "<button class='perigo mini' data-excluir-conta='" + conta.id + "'>Excluir</button>" +
        "</td>" +
      "</tr>";
  }
}

formConta.addEventListener("submit", async (evento) => {
  evento.preventDefault();

  const dados = {
    name: contaNome.value.trim(),
    initialBalance: Number(contaSaldo.value)
  };

  try {
    if (contaId.value) {
      await apiAtualizarConta(contaId.value, dados);
      avisar("Conta alterada.", "ok");
    } else {
      await apiCriarConta(dados);
      avisar("Conta criada.", "ok");
    }

    limparConta();
    await carregarTudo();
  } catch (erro) {
    avisar(erro.message, "erro");
  }
});

document.getElementById("tabelaContas").addEventListener("click", async (evento) => {
  const botao = evento.target;

  if (botao.dataset.editarConta) {
    const conta = await apiConta(botao.dataset.editarConta);

    contaId.value = conta.id;
    contaNome.value = conta.name;
    contaSaldo.value = conta.initialBalance;

    contaSalvar.textContent = "Atualizar conta";
    contaCancelar.hidden = false;
    contaNome.focus();
    return;
  }

  if (botao.dataset.excluirConta) {
    if (!confirm("Excluir esta conta?")) {
      return;
    }

    try {
      await apiExcluirConta(botao.dataset.excluirConta);
      avisar("Conta excluída.", "ok");
      await carregarTudo();
    } catch (erro) {
      // Aqui cai a recusa da API quando a conta ainda tem
      // lançamentos. Não é erro de programa, é regra de negócio.
      avisar(erro.message, "erro");
    }
  }
});

contaCancelar.addEventListener("click", limparConta);

function limparConta() {
  formConta.reset();
  contaId.value = "";
  contaSalvar.textContent = "Adicionar conta";
  contaCancelar.hidden = true;
}

// ============ CATEGORIAS ============

const formCategoria = document.getElementById("formCategoria");
const categoriaId = document.getElementById("categoriaId");
const categoriaNome = document.getElementById("categoriaNome");
const categoriaTeto = document.getElementById("categoriaTeto");
const categoriaSalvar = document.getElementById("categoriaSalvar");
const categoriaCancelar = document.getElementById("categoriaCancelar");

async function carregarCategorias() {
  const categorias = await apiCategorias();
  const corpo = document.getElementById("tabelaCategorias");

  corpo.innerHTML = "";

  for (const categoria of categorias) {
    const teto = categoria.monthlyBudget > 0
      ? dinheiro(categoria.monthlyBudget)
      : "<span style='color:var(--neutral-500)'>sem limite</span>";

    corpo.innerHTML +=
      "<tr>" +
        "<td>" + categoria.id + "</td>" +
        "<td>" + escapar(categoria.name) + "</td>" +
        "<td class='num'>" + teto + "</td>" +
        "<td class='acoes'>" +
          "<button class='secundario mini' data-editar-categoria='" + categoria.id + "'>Editar</button> " +
          "<button class='perigo mini' data-excluir-categoria='" + categoria.id + "'>Excluir</button>" +
        "</td>" +
      "</tr>";
  }
}

formCategoria.addEventListener("submit", async (evento) => {
  evento.preventDefault();

  const dados = {
    name: categoriaNome.value.trim(),
    monthlyBudget: Number(categoriaTeto.value)
  };

  try {
    if (categoriaId.value) {
      await apiAtualizarCategoria(categoriaId.value, dados);
      avisar("Categoria alterada.", "ok");
    } else {
      await apiCriarCategoria(dados);
      avisar("Categoria criada.", "ok");
    }

    limparCategoria();
    await carregarTudo();
  } catch (erro) {
    avisar(erro.message, "erro");
  }
});

document.getElementById("tabelaCategorias").addEventListener("click", async (evento) => {
  const botao = evento.target;

  if (botao.dataset.editarCategoria) {
    const categoria = await apiCategoria(botao.dataset.editarCategoria);

    categoriaId.value = categoria.id;
    categoriaNome.value = categoria.name;
    categoriaTeto.value = categoria.monthlyBudget;

    categoriaSalvar.textContent = "Atualizar categoria";
    categoriaCancelar.hidden = false;
    categoriaNome.focus();
    return;
  }

  if (botao.dataset.excluirCategoria) {
    if (!confirm("Excluir esta categoria?")) {
      return;
    }

    try {
      await apiExcluirCategoria(botao.dataset.excluirCategoria);
      avisar("Categoria excluída.", "ok");
      await carregarTudo();
    } catch (erro) {
      avisar(erro.message, "erro");
    }
  }
});

categoriaCancelar.addEventListener("click", limparCategoria);

function limparCategoria() {
  formCategoria.reset();
  categoriaId.value = "";
  categoriaSalvar.textContent = "Adicionar categoria";
  categoriaCancelar.hidden = true;
}

// ============ início ============

async function carregarTudo() {
  try {
    await carregarContas();
    await carregarCategorias();
  } catch (erro) {
    avisar("Não foi possível falar com a API: " + erro.message, "erro");
  }
}

carregarTudo();
