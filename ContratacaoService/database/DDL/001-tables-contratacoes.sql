-- Tabela de contratações de seguro
CREATE TABLE contratacoes (
    id UUID PRIMARY KEY,
    proposta_id UUID NOT NULL,
    numero_contrato VARCHAR(50) NOT NULL UNIQUE,
    data_contratacao TIMESTAMP NOT NULL,
    valor_premio DECIMAL(15,2) NOT NULL,
    status_contrato VARCHAR(20) NOT NULL,
    data_inicio_vigencia DATE NOT NULL,
    data_fim_vigencia DATE NOT NULL,
    data_criacao TIMESTAMP NOT NULL,
    data_atualizacao TIMESTAMP NOT NULL
);

-- Comentários das colunas
COMMENT ON TABLE contratacoes IS 'Tabela de contratações de seguro';
COMMENT ON COLUMN contratacoes.id IS 'Identificador único da contratação';
COMMENT ON COLUMN contratacoes.proposta_id IS 'Identificador da proposta que originou esta contratação';
COMMENT ON COLUMN contratacoes.numero_contrato IS 'Número único do contrato gerado automaticamente';
COMMENT ON COLUMN contratacoes.data_contratacao IS 'Data em que o contrato foi criado';
COMMENT ON COLUMN contratacoes.valor_premio IS 'Valor do prêmio do seguro';
COMMENT ON COLUMN contratacoes.status_contrato IS 'Status do contrato (Ativo, Suspenso, Cancelado, Vencido)';
COMMENT ON COLUMN contratacoes.data_inicio_vigencia IS 'Data de início da vigência do contrato';
COMMENT ON COLUMN contratacoes.data_fim_vigencia IS 'Data de fim da vigência do contrato';
COMMENT ON COLUMN contratacoes.data_criacao IS 'Data de criação do registro';
COMMENT ON COLUMN contratacoes.data_atualizacao IS 'Data da última atualização do registro';