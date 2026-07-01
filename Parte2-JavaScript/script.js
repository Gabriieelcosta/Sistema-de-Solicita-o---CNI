document.addEventListener('DOMContentLoaded', () => {
  const form = document.getElementById('formSolicitacao');
  const mensagemErro = document.getElementById('mensagemErro');
  const resumo = document.getElementById('resumo');
  const listaResumo = document.getElementById('listaResumo');

  const campos = {
    nomeSolicitante: { elemento: document.getElementById('nomeSolicitante'), rotulo: 'Nome do solicitante' },
    tipoServico: { elemento: document.getElementById('tipoServico'), rotulo: 'Tipo de serviço' },
    descricaoServico: { elemento: document.getElementById('descricaoServico'), rotulo: 'Descrição do serviço' },
    setorSolicitante: { elemento: document.getElementById('setorSolicitante'), rotulo: 'Setor solicitante' },
  };

  form.addEventListener('submit', (evento) => {
    evento.preventDefault();

    const camposFaltando = validarCampos(campos);

    if (camposFaltando.length > 0) {
      exibirErro(camposFaltando);
      resumo.hidden = true;
      return;
    }

    esconderErro();
    exibirResumo(campos);
  });

  function validarCampos(campos) {
    const faltando = [];

    for (const chave in campos) {
      const valor = campos[chave].elemento.value.trim();
      if (valor === '') {
        faltando.push(campos[chave].rotulo);
      }
    }

    return faltando;
  }

  function exibirErro(camposFaltando) {
    mensagemErro.textContent = `Preencha os campos obrigatórios: ${camposFaltando.join(', ')}.`;
    mensagemErro.hidden = false;
  }

  function esconderErro() {
    mensagemErro.hidden = true;
    mensagemErro.textContent = '';
  }

  function exibirResumo(campos) {
    listaResumo.innerHTML = '';

    for (const chave in campos) {
      const item = document.createElement('li');
      item.textContent = `${campos[chave].rotulo}: ${campos[chave].elemento.value.trim()}`;
      listaResumo.appendChild(item);
    }

    resumo.hidden = false;
    resumo.scrollIntoView({ behavior: 'smooth' });
  }
});
