# Parte 2 – Formulário de Solicitação de Serviços Internos (JavaScript)

## Como executar

Abra o arquivo `index.html` diretamente no navegador (duplo clique ou "Abrir com" o
navegador de sua preferência). Não é necessário servidor.

## Arquivos

- `index.html` — estrutura do formulário (campos: nome do solicitante, tipo de serviço,
  descrição do serviço, setor solicitante).
- `style.css` — estilização simples, só para deixar o formulário legível.
- `script.js` — toda a lógica de validação e exibição do resumo.

## Lógica aplicada

- Ao clicar em **Enviar**, o evento `submit` do formulário é interceptado
  (`preventDefault()`) para controlar a validação manualmente em vez de deixar o
  navegador recarregar a página.
- **Validação**: a função `validarCampos` percorre os 4 campos e verifica se, depois de
  removido espaços em branco (`trim()`), o valor está vazio. Os campos faltando são
  coletados em uma lista.
- **Mensagem de erro**: se houver campos faltando, `exibirErro` monta uma mensagem
  dizendo exatamente quais campos precisam ser preenchidos e a exibe (removendo o
  atributo `hidden`). Se o usuário corrigir e reenviar, a mensagem some (`esconderErro`).
- **Resumo dinâmico**: se todos os campos estiverem preenchidos, `exibirResumo` limpa
  qualquer resumo anterior e cria dinamicamente um item de lista (`<li>`) para cada
  campo, inserindo no DOM. A seção de resumo fica oculta por padrão (`hidden`) e só
  aparece após um envio válido, com um scroll suave até ela.

## Decisões de organização

Os campos do formulário são referenciados uma única vez em um objeto `campos` (com
elemento DOM + rótulo de exibição), evitando repetir `document.getElementById` várias
vezes e mantendo a associação entre o campo técnico (`id`) e o texto amigável usado nas
mensagens de erro e no resumo.
