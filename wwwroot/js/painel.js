// Tela do painel. Monta os três blocos a partir da API.

const hoje = new Date();
const ANO = hoje.getFullYear();
const MES = hoje.getMonth() + 1;

async function carregar() {
  try {
    // Busca as três listas e monta tudo.
    const contas = await apiContas();
    const categorias = await apiCategorias();
    const lancamentos = await apiLancamentos();

    await montarContas(contas);
    await montarOrcamentos(categorias);
    montarLancamentos(lancamentos, categorias, contas);
  } catch (erro) {
    avisar("Não foi possível falar com a API: " + erro.message, "erro");
  }
}

async function montarContas(contas) {
  const area = document.getElementById("contas");
  area.innerHTML = "";

  let total = 0;

  for (const conta of contas) {
    // O saldo não vem na conta: é um endpoint próprio, porque é
    // calculado em cima dos lançamentos.
    const resposta = await apiSaldo(conta.id);
    total = total + resposta.balance;

    const negativo = resposta.balance < 0 ? " negativo" : "";

    area.innerHTML += `
      <div class="cartao">
        <div class="rotulo">${escapar(conta.name)}</div>
        <div class="valor${negativo}">${dinheiro(resposta.balance)}</div>
        <div class="nota">inicial ${dinheiro(conta.initialBalance)}</div>
      </div>`;
  }

  // O total é a soma dos saldos, calculada aqui na tela.
  area.innerHTML += `
    <div class="cartao destaque">
      <div class="rotulo">Total</div>
      <div class="valor">${dinheiro(total)}</div>
      <div class="nota">${contas.length} conta(s)</div>
    </div>`;
}

async function montarOrcamentos(categorias) {
  const area = document.getElementById("orcamentos");
  area.innerHTML = "";

  let mostrou = 0;

  for (const categoria of categorias) {
    const relatorio = await apiOrcamento(categoria.id, ANO, MES);

    // Categoria sem teto definido não entra: não há "quanto falta".
    if (!relatorio.hasBudget) {
      continue;
    }

    mostrou++;

    const usado = (relatorio.spent / relatorio.budget) * 100;
    const largura = Math.min(usado, 100);

    let cor = "";
    if (usado >= 100) { cor = "estourou"; }
    else if (usado >= 80) { cor = "atencao"; }

    area.innerHTML += `
      <div class="orcamento">
        <div class="linha">
          <span class="nome">${escapar(relatorio.category)}</span>
          <span class="numeros">
            ${dinheiro(relatorio.spent)} de ${dinheiro(relatorio.budget)}
            &middot; resta ${dinheiro(relatorio.remaining)}
          </span>
        </div>
        <div class="barra"><span class="${cor}" style="width:${largura}%"></span></div>
      </div>`;
  }

  if (mostrou === 0) {
    area.innerHTML = `<div class="vazio">Nenhuma categoria com orçamento definido.</div>`;
  }
}

function montarLancamentos(lancamentos, categorias, contas) {
  const corpo = document.getElementById("lancamentos");
  corpo.innerHTML = "";

  document.getElementById("vazio").hidden = lancamentos.length > 0;

  // Mais recentes primeiro, e só os 10 últimos nesta tela.
  const ordenados = lancamentos.slice().reverse().slice(0, 10);

  for (const l of ordenados) {
    const receita = l.type === RECEITA;

    corpo.innerHTML += `
      <tr>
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
      </tr>`;
  }
}

// O lançamento guarda só o id. O nome vem da lista correspondente —
// é a mesma junção que um banco faria com JOIN.
function nomeDe(lista, id) {
  for (const item of lista) {
    if (item.id === id) {
      return item.name;
    }
  }
  return "(removida)";
}

carregar();
