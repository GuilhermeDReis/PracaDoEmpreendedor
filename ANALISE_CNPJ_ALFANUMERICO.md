# Análise de Impacto: CNPJ Alfanumérico

## Resumo Executivo

Esta análise identifica todos os pontos do sistema que precisarão ser alterados para suportar CNPJs alfanuméricos (com letras e números) ao invés de apenas numéricos.

**Situação Atual:**
- CNPJ armazenado como **string numérica** (sem formatação) no banco de dados
- Sistema aplica **conversões numéricas** (Convert.ToUInt64/ToDouble) para formatação visual
- Máscaras JavaScript esperam apenas dígitos numéricos
- Validações assumem 14 dígitos numéricos

**Impacto:** Identificados **100+ arquivos** com referências a CNPJ

---

## 1. 🔴 CRÍTICO - Conversões Numéricas (Falharão Imediatamente)

### Arquivos que usam Convert.ToDouble/ToUInt64

#### `/FEESC.Model/CDL/PracaEmpreendedor/BcBoletimInformacaoCDL.cs`
**Linhas:** 157-166, 168-177
**Problema:** Propriedades computadas `CpfCnpjFormatado` e `CpfCnpjContadorFormatado`
**Método atual:** `Convert.ToDouble(CpfCnpj).ToString(mask)`
**Impacto:** Exceção ao tentar converter string alfanumérica para double

---

#### `/FEESC.Model/Util.cs`
**Linhas:** 68-76
**Problema:** Método `FormataCpfCnpj(string cpfCnpj)`
**Método atual:** `Convert.ToUInt64(cpfCnpj).ToString(@"00\.000\.000\/0000\-00")`
**Impacto:** Exceção ao tentar converter string alfanumérica para UInt64

---

#### `/FEESC.Model/CDL/PracaEmpreendedor/EmailPracaEmpreendedor.cs`
**Linhas:** 78, 80, 111, 113, 144, 146
**Problema:** 6 ocorrências de formatação usando `Convert.ToUInt64`
**Impacto:** Emails não serão enviados corretamente

---

#### `/FEESC.Report/BICIM/CertidaoDeBaixaDeInscMunicipal.cs`
**Linha:** 35
**Problema:** Formatação de CNPJ no relatório
**Método atual:** `Convert.ToUInt64(pessoaPjContribuinte.CpfCnpj).ToString(@"00\.000\.000\/0000\-00")`
**Impacto:** Relatório falhará ao gerar

---

#### `/PracaDoEmpreendedor/Pages/PracaEmpreendedor/PracaEmpreendedorConsulta.aspx.cs`
**Linhas:** 117, 137
**Problema:** Formatação de CNPJ em grid e callback
**Método atual:** `Convert.ToUInt64(cnpj).ToString(@"00\.000\.000\/0000\-00")`
**Impacto:** Grid não exibirá CNPJs corretamente

---

#### `/PracaDoEmpreendedor/Pages/PracaEmpreendedor/PracaEmpreendedorConsultaBaixa.aspx.cs`
**Linha:** 87
**Problema:** Formatação de CNPJ
**Impacto:** Consulta de baixa não funcionará

---

#### `/FEESC.Report/Siatu/Alvara/AlvaraPreVisualizacaoBicim.cs`
**Linha:** 301
**Problema:** Formatação de CNPJ em relatório de alvará
**Método atual:** `Convert.ToUInt64(BcBoletimInformacao.CpfCnpj).ToString(@"00\.000\.000\/0000\-00")`
**Impacto:** Pré-visualização de alvará falhará

---

### Relatórios que usam formatação numérica

#### `/FEESC.Report/Siatu/Boleto/InformacoesBoleto.cs`
**Linhas:** 151, 161, 187, 190

#### `/FEESC.Report/Siatu/Boleto/BoletoContribuicaoBatalhao.cs`
**Linhas:** 162, 171, 183, 195

#### `/FEESC.Report/Siatu/Boleto/TermoConfissaoDARefis2013.cs`
**Linhas:** 37, 154, 171, 179

#### `/FEESC.Report/Siatu/Boleto/BoletoNovo.cs`
**Linhas:** 213, 223, 252, 265

#### `/FEESC.Report/Siatu/Boleto/Boleto2016.cs`
**Linhas:** 182, 192, 221, 234

#### `/FEESC.Report/Siatu/Boleto/Boleto.cs`
**Linhas:** 208, 217, 229, 241

#### `/FEESC.Report/Siatu/Boleto/SimulacaoParcISSHomolog.cs`
**Linha:** 29

#### `/FEESC.Report/Siatu/Boleto/GuiaRecolhimentoParcelasContribuinte.cs`
**Linha:** 70

#### `/FEESC.Report/Siatu/Alvara/AlvaraLocalizFunc.cs`
Múltiplas ocorrências de formatação

#### `/FEESC.Report/BICIM/RelatorioComprovacaoBicim.cs`
**Linha:** 44

---

## 2. 🟡 ATENÇÃO - Máscaras e Validações JavaScript

### `/PracaDoEmpreendedor/Pages/PracaEmpreendedor/PracaEmpreendedorConsulta.aspx`

**Linhas:** 156-164
**Problema:** Campo de filtro `tbxCfpCnpj` com máscara JavaScript
**Atributos atuais:**
- `MaxLength="18"` (formato: XX.XXX.XXX/XXXX-XX)
- `KeyPress`: `AplicarMascaraCpfCnpj(s)`

**Linhas:** 60-92
**Problema:** Função JavaScript `cpfCnpj(v)` aplica máscara com regex
**Impacto:** Não aceita caracteres alfanuméricos, apenas dígitos

**Linhas:** 239, 241
**Problema:** Colunas do grid
- `BC_INF_CNPJ_FORMATADO_CUSTOM_UNBOUND` (UnboundColumn)
- `BC_INF_CNPJ` (Hidden)

---

## 3. 🟠 MODERADO - Queries SQL e Filtros

### `/FEESC.Model/BLL/PracaEmpreendedor/BcBoletimInformacaoBLL.cs`

**Linha 83:** `SELECT cpf_cnpj FROM...`
**Linha 92:** `SELECT cpf_cnpj_contador FROM...`
**Linha 223:** `ON bcboin.cpf_cnpj = pepjco.cpf_cnpj`
**Linha 373:** `AND b.cpf_cnpj = '{cnpj_sem_mascara}'`

**Impacto:** Queries funcionarão, mas filtros de busca precisam considerar formato alfanumérico

---

### `/FEESC.Model/BLL/PracaEmpreendedor/BcAnaliseDocumentacaoBLL.cs`

**Linhas:** 128, 138, 163, 204
**Problema:** Múltiplas queries com filtro por `cpf_cnpj`

**Linhas:** 232, 301, 366
**Problema:** Remoção de máscara usando `.Replace(".", "").Replace("/", "").Replace("-", "")`
**Impacto:** Continua funcionando, mas precisa garantir que armazenamento é sem máscara

---

### `/FEESC.Model/BLL/Siatu/PessoaBLL.cs`

**Linha 304:** `RetornaPessoaPorCPFCNPJ(string cpf_cnpj)` - `WHERE CPF_CNPJ = '{cpf_cnpj}'`
**Linha 315:** `RetornaPessoaPorcpf_cnpj(string cpf_cnpj)` - `WHERE CPF_CNPJ LIKE '{cpf_cnpj}%'`
**Linha 334:** `RetornaPessoaCpf_Cnpj(string cpf_cnpj)` - `WHERE CPF_CNPJ = '{cpf_cnpj}'`
**Linhas:** 690, 697 - Contadores de CPF/CNPJ

**Impacto:** Buscas exatas funcionarão, mas LIKE pode ter comportamento diferente

---

### `/FEESC.Model/BLL/Siatu/PessoaPjContribuinteBLL.cs`

**Linha 93:** `AND cpf_cnpj = '{cnpj}'`
**Linha 204:** `WHERE c.cpf_cnpj = '{cpfCnpj}'`
**Linha 320:** `WHERE SUBSTR(ppjcont.cpf_cnpj,0,8) = '{Cnpj}'` ⚠️ **ATENÇÃO: SUBSTR assumindo números**
**Linha 332:** `WHERE pepjco.CPF_CNPJ LIKE '{cnpj}%'`
**Linha 361:** `ON bc.cpf_cnpj = pc.cpf_cnpj`

**Impacto:** SUBSTR na linha 320 pode ter comportamento inesperado com alfanuméricos

---

### `/FEESC.Model/BLL/Visa/ViPessoaPfPjSiatuBLL.cs`

**Linhas:** 93, 160, 164, 888, 892, 918, 933, 951, 958
**Problema:** Múltiplas queries com `cpf_cnpj_pesquisa`

**Linha 984:** `RetornaEmpresasContadorByCpfCnpjPfPj(String pCpf_cnpj)`

---

### `/FEESC.Model/BLL/Siatu/ViImovelBLL.cs`

**Linhas:** 184, 738, 799, 858
**Problema:** `AND pes.CPF_CNPJ = '{cpf_cnpj}'`

---

### `/FEESC.Model/BLL/SiatuWeb/SwRenovaAlvaraBLL.cs`

**Linhas:** 197, 202
**Problema:** `AND pes.cpf_cnpj = :cpf_cnpj`

---

### Função Oracle FORMATACPF_CNPJ

#### `/FEESC.Model/BLL/Faema/FmAcaoFiscalizacaoBLL.cs`
**Linhas:** 39, 48
**Problema:** `SIATUBLU.FORMATACPF_CNPJ(CPF_CNPJ_AUTUADO)`
**Impacto:** Função Oracle precisa ser atualizada para aceitar alfanuméricos

#### `/FEESC.Model/BLL/SRL/SiatuWeb/UnidadeAvaliacaoPessoaBLL.cs`
**Linha 17:** `formatacpf_cnpj(pjc.cpf_cnpj) as cpf_cnpj`
**Impacto:** Função Oracle precisa ser atualizada

---

## 4. 🟢 OK - Modelos e Mapeamentos (Apenas Verificação)

### Modelos de Entidade (já são String, OK)

#### `/FEESC.Model/CDL/PracaEmpreendedor/BcBoletimInformacaoCDL.cs`
**Linhas:** 145-155, 93
- `public virtual string CpfCnpj { get; set; }`
- `public virtual string CpfCnpjContador { get; set; }`

**Mapeamento NHibernate:** `BcBoletimInformacaoCDL.hbm.xml`
- Linha 16: `CPF_CNPJ` (String)
- Linha 34: `CPF_CNPJ_CONTADOR` (String)

---

#### `/FEESC.Model/CDL/Siatu/PessoaCDL.hbm.xml`
**Linha 8:** `<property name="CpfCnpj" column="CPF_CNPJ" type="System.String" />`

---

#### `/FEESC.Model/CDL/Siatu/PessoaPjContribuinteCDL.hbm.xml`
**Linha 23:** `<property name="CpfCnpj" column="CPF_CNPJ" type="System.String" />`

---

#### `/FEESC.Model/CDL/Siatu/ViPessoaTodasCDL.cs`
**Linhas:** 196-206, 208-212
- `public virtual string CpfCnpj { get; set; }`
- `public string CpfCnpjFormatado { get; set; }` (propriedade computada)

---

#### `/FEESC.Model/CDL/Siatu/ViPessoaJuridicaSiatuCDL.cs`
**Linhas:** 63-69
- `public virtual string CpfCnpj { get; set; }`

---

#### `/FEESC.Model/CDL/Visa/ViPessoaSiatuCDL.cs`
**Linhas:** 65-71
- `public virtual string CpfCnpj { get; set; }`

---

### Modelos REGIN (Integração)

#### `/FEESC.Model/CDL/Regin/PedidoViabilidadeReginCDL.cs`
**Linhas:** 25-26
- `public string CpfCnpj { get; set; }`
- `public string CpfCnpjSolicitante { get; set; }`

**Mapeamento:** `PedidoViabilidadeReginCDL.hbm.xml` (linhas 16-17)

---

#### `/FEESC.Model/CDL/Regin/LegalizacaoReginContadorCDL.cs`
**Linha 12:** `public string CpfCnpj { get; set; }`

---

#### `/FEESC.Model/CDL/Regin/LegalizacaoReginSocioCDL.cs`
**Linha 15:** `public string CpfCnpj { get; set; }`

---

## 5. 🔵 VALIDAÇÕES E REGRAS DE NEGÓCIO

### `/FEESC.Model/BLL/IFe/IfDesDifPessoaBLL.cs`

**Linhas:** 59-140
**Método:** `ValidaCpfCnpj(string cpf_cnpj)`

**Lógica atual:**
- Se 11 dígitos → valida como CPF (`FeescUtil.ValidaCPF`)
- Se 14 dígitos → valida como CNPJ (`FeescUtil.ValidaCNPJ`)
- Retorna pessoa por `RetornaPessoaPorCPFCNPJ`

**Impacto:**
- Validação de dígitos verificadores precisa ser atualizada
- Lógica de contagem de caracteres precisa considerar letras

---

### `/FEESC.Model/Handlers/ItegracaoRegin/RetornoPedidoViabilidadeReginHandler.cs`

**Linhas:** 84, 86
**Problema:** Valida CpfCnpj de requerente e solicitante

**Linhas:** 109-122
**Método:** `ValidarPessoa(RetornoUsuario retorno, string cpfCnpj, string qualPessoa)`
- Verifica se cpfCnpj está vazio
- Busca pessoa por `retornaListaPessoaPorCpfCnpjCartografia(cpfCnpj)`

**Linhas:** 130-135
**Mensagens de validação:**
- `CpfCnpjNaoConstaNosCadastros`
- `CpfCnpjInvalido`
- `CpfCnpjnulo`

**Impacto:** Validações precisam aceitar formato alfanumérico

---

## 6. 🎨 Interface de Usuário - Exibição

### User Controls (Somente Leitura - OK)

#### `/PracaDoEmpreendedor/Pages/PracaEmpreendedor/UserControl/UCContador.ascx`
**Linhas:** 18, 21
- Label "CNPJ/CPF"
- TextBox `tbxCnpjCpfContador` (ReadOnly) - Width: 115px

**Code-Behind:** `UCContador.ascx.cs` - Linha 21
- `tbxCnpjCpfContador.Text = boletim.CpfCnpjContadorFormatado;`

**Impacto:** OK para leitura, mas depende da propriedade `CpfCnpjContadorFormatado` ser corrigida

---

#### `/PracaDoEmpreendedor/Pages/PracaEmpreendedor/UserControl/UCInfoBoletim.ascx`
**Linhas:** 154, 157
- Label "CNPJ/CPF"
- TextBox `tbxCnpjCpf` (ReadOnly) - Width: 132px

**Code-Behind:** `UCInfoBoletim.ascx.cs` - Linha 83
- `tbxCnpjCpf.Text = boletim.CpfCnpjFormatado;`

**Impacto:** OK para leitura, mas depende da propriedade `CpfCnpjFormatado` ser corrigida

---

## 7. 🔧 Configurações e Integrações

### Web Config

#### `/PracaDoEmpreendedor/Web.config`
#### `/release_tmp/Web.config`

**Problema:** Configurações relacionadas a CNPJ da instituição (REGIN)
- `AppSettings["REGIN_CNPJ_INSTITUICAO"]`

**Impacto:** Verificar se valor configurado precisa ser atualizado

---

### Web Services

#### `/PracaDoEmpreendedor/Service References/AnaliseDocumentosVisa/AnaliseDocumentos.wsdl`
#### `/release_tmp/Service References/AnaliseDocumentosVisa/AnaliseDocumentos.wsdl`

**Problema:** Definições de WSDL com campos CNPJ
**Impacto:** Verificar se contratos de serviço precisam ser atualizados

---

### Handlers de Integração REGIN

#### `/FEESC.Model/Handlers/ItegracaoRegin/FinalizaProtocoloReginHandler.cs`
**Impacto:** Verificar se integração externa aceita CNPJ alfanumérico

#### `/FEESC.Model/Handlers/ItegracaoRegin/RegistraAnaliseReginHandler.cs`
**Impacto:** Verificar validações de CpfCnpj

#### `/FEESC.Model/Handlers/ItegracaoRegin/RetornoPedidoViabilidadeCNAEHandler.cs`
**Impacto:** Comentários indicam validações de CpfCnpj

---

### Dados de Teste

#### `/FEESC.Model/Commands/Output/Fake/FakeObjetoPedidoViabilidade.cs`
**Linhas:** 31-32
**Problema:** Atribuição de CpfCnpj e CpfCnpjSolicitante em dados fake
**Impacto:** Atualizar dados de teste para incluir CNPJs alfanuméricos

---

## 8. 📊 Resumo por Prioridade

### 🔴 PRIORIDADE CRÍTICA (13 arquivos)
**Falharão imediatamente com CNPJ alfanumérico:**

1. `FEESC.Model/CDL/PracaEmpreendedor/BcBoletimInformacaoCDL.cs`
2. `FEESC.Model/Util.cs`
3. `FEESC.Model/CDL/PracaEmpreendedor/EmailPracaEmpreendedor.cs`
4. `FEESC.Report/BICIM/CertidaoDeBaixaDeInscMunicipal.cs`
5. `PracaDoEmpreendedor/Pages/PracaEmpreendedor/PracaEmpreendedorConsulta.aspx.cs`
6. `PracaDoEmpreendedor/Pages/PracaEmpreendedor/PracaEmpreendedorConsultaBaixa.aspx.cs`
7. `FEESC.Report/Siatu/Alvara/AlvaraPreVisualizacaoBicim.cs`
8. `FEESC.Report/Siatu/Boleto/InformacoesBoleto.cs`
9. `FEESC.Report/Siatu/Boleto/BoletoContribuicaoBatalhao.cs`
10. `FEESC.Report/Siatu/Boleto/TermoConfissaoDARefis2013.cs`
11. `FEESC.Report/Siatu/Boleto/BoletoNovo.cs`
12. `FEESC.Report/Siatu/Boleto/Boleto2016.cs`
13. `FEESC.Report/Siatu/Boleto/Boleto.cs`

---

### 🟡 PRIORIDADE ALTA (2 arquivos)
**Máscaras e validações de entrada:**

1. `PracaDoEmpreendedor/Pages/PracaEmpreendedor/PracaEmpreendedorConsulta.aspx` (JavaScript)
2. `FEESC.Model/BLL/IFe/IfDesDifPessoaBLL.cs` (Validações)

---

### 🟠 PRIORIDADE MÉDIA (10+ arquivos)
**Queries SQL e filtros:**

1. `FEESC.Model/BLL/PracaEmpreendedor/BcBoletimInformacaoBLL.cs`
2. `FEESC.Model/BLL/PracaEmpreendedor/BcAnaliseDocumentacaoBLL.cs`
3. `FEESC.Model/BLL/Siatu/PessoaBLL.cs`
4. `FEESC.Model/BLL/Siatu/PessoaPjContribuinteBLL.cs` ⚠️ **SUBSTR na linha 320**
5. `FEESC.Model/BLL/Visa/ViPessoaPfPjSiatuBLL.cs`
6. `FEESC.Model/BLL/Siatu/ViImovelBLL.cs`
7. `FEESC.Model/BLL/SiatuWeb/SwRenovaAlvaraBLL.cs`
8. `FEESC.Model/BLL/Faema/FmAcaoFiscalizacaoBLL.cs` (Função Oracle)
9. `FEESC.Model/BLL/SRL/SiatuWeb/UnidadeAvaliacaoPessoaBLL.cs` (Função Oracle)

---

### 🔵 PRIORIDADE BAIXA (5+ arquivos)
**Verificação e testes:**

1. User Controls (UCContador, UCInfoBoletim)
2. Handlers de integração REGIN
3. Web Services (WSDL)
4. Configurações (Web.config)
5. Dados de teste (FakeObjetoPedidoViabilidade)

---

## 9. 🎯 Pontos de Atenção Especiais

### 🚨 Função Oracle: `FORMATACPF_CNPJ`
**Arquivos que usam:**
- `FmAcaoFiscalizacaoBLL.cs`
- `UnidadeAvaliacaoPessoaBLL.cs`

**Ação necessária:** Atualizar a função no banco Oracle para aceitar caracteres alfanuméricos

---

### 🚨 SUBSTR em CNPJ
**Arquivo:** `PessoaPjContribuinteBLL.cs` - Linha 320
**Query:** `WHERE SUBSTR(ppjcont.cpf_cnpj,0,8) = '{Cnpj}'`

**Ação necessária:** Revisar lógica de substring - pode ter comportamento inesperado com letras

---

### 🚨 Tamanho do Campo
**Formato atual:** XX.XXX.XXX/XXXX-XX (18 caracteres com máscara)
**Novo formato:** Precisa ser definido - quantas letras são permitidas? Em quais posições?

**Arquivos afetados:**
- `PracaEmpreendedorConsulta.aspx` - `MaxLength="18"`
- `UCContador.ascx` - `Width: 115px`
- `UCInfoBoletim.ascx` - `Width: 132px`

---

## 10. 📋 Checklist de Implementação Recomendado

### Fase 1: Análise e Planejamento
- [ ] Definir formato exato do CNPJ alfanumérico (posições das letras, máscara)
- [ ] Validar regra de negócio com Receita Federal
- [ ] Verificar tamanho máximo do campo no banco de dados
- [ ] Definir novo algoritmo de validação de dígitos verificadores
- [ ] Mapear integrações externas (REGIN, etc.) que precisam ser validadas

### Fase 2: Banco de Dados e Funções Oracle
- [ ] Atualizar função `SIATUBLU.FORMATACPF_CNPJ` no Oracle
- [ ] Validar campos VARCHAR têm tamanho suficiente
- [ ] Testar queries com SUBSTR, LIKE, e comparações

### Fase 3: Camada de Modelo (CRÍTICO)
- [ ] Criar novo método de formatação que NÃO use conversão numérica
- [ ] Atualizar `BcBoletimInformacaoCDL.cs` (propriedades computadas)
- [ ] Atualizar `Util.cs` (método FormataCpfCnpj)
- [ ] Atualizar `EmailPracaEmpreendedor.cs` (6 ocorrências)

### Fase 4: Relatórios (CRÍTICO)
- [ ] Atualizar todos os arquivos de relatório (13 arquivos)
- [ ] Testar geração de PDFs com CNPJs alfanuméricos
- [ ] Validar impressões e certidões

### Fase 5: Interface de Usuário
- [ ] Atualizar JavaScript de máscara em `PracaEmpreendedorConsulta.aspx`
- [ ] Atualizar validações de input para aceitar letras
- [ ] Ajustar `MaxLength` se necessário
- [ ] Testar copy/paste de CNPJs alfanuméricos

### Fase 6: Validações e Regras de Negócio
- [ ] Atualizar `ValidaCpfCnpj` em `IfDesDifPessoaBLL.cs`
- [ ] Atualizar `ValidarPessoa` em handlers REGIN
- [ ] Criar/atualizar regex de validação
- [ ] Atualizar mensagens de erro

### Fase 7: Queries e BLL
- [ ] Revisar todos os BLL (10 arquivos)
- [ ] Validar filtros e buscas
- [ ] Atenção especial para `PessoaPjContribuinteBLL.cs` (SUBSTR)
- [ ] Testar performance de queries

### Fase 8: Testes
- [ ] Criar CNPJs alfanuméricos de teste
- [ ] Testar todos os fluxos críticos
- [ ] Testar impressões e relatórios
- [ ] Testar integrações externas
- [ ] Validar migração de dados existentes

### Fase 9: Integração e Configuração
- [ ] Validar Web Services (WSDL)
- [ ] Atualizar configurações (Web.config)
- [ ] Testar handlers REGIN
- [ ] Validar dados fake para testes

---

## 11. 🎓 Recomendações Técnicas

### Criar Classe Utilitária Centralizada
```
Criar: FEESC.Model/Util/CnpjFormatter.cs
Métodos sugeridos:
- FormatarCnpj(string cnpj) : string
- RemoverMascara(string cnpj) : string
- ValidarCnpj(string cnpj) : bool
- ValidarDigitoVerificador(string cnpj) : bool
```

### Padrão de Formatação
- Armazenamento: sem máscara (apenas letras e números)
- Exibição: com máscara (XX.XXX.XXX/XXXX-XX)
- Validação: aceitar com ou sem máscara, normalizar antes de validar

### Testes Unitários
Criar testes para:
- CNPJs numéricos (legados)
- CNPJs alfanuméricos (novos)
- CNPJs com máscara
- CNPJs sem máscara
- Validação de dígitos verificadores
- Conversões e formatações

---

## 12. 📞 Contatos e Próximos Passos

**Documentação gerada em:** 2025-11-19

**Total de arquivos identificados:** 100+
**Arquivos críticos:** 13
**Arquivos de alta prioridade:** 2
**Arquivos de média prioridade:** 10+

**Próxima ação recomendada:** Validar com a equipe de negócio o formato exato do CNPJ alfanumérico antes de iniciar implementação.

---

*Este documento foi gerado automaticamente através de análise do codebase. Todos os caminhos de arquivo são absolutos a partir de `/home/user/PracaDoEmpreendedor`.*
