-- Tabela de propostas de seguro
CREATE TABLE propostas (
    id UUID PRIMARY KEY,
    nome_segurado VARCHAR(255) NOT NULL,
    cpf_segurado VARCHAR(11) NOT NULL,
    valor_seguro DECIMAL(15,2) NOT NULL,
    tipo_seguro VARCHAR(100) NOT NULL,
    status VARCHAR(20) NOT NULL,
    data_criacao TIMESTAMP NOT NULL,
    data_atualizacao TIMESTAMP NOT NULL
);

-- Comentários das colunas
COMMENT ON TABLE propostas IS 'Tabela de propostas de seguro';
COMMENT ON COLUMN propostas.id IS 'Identificador único da proposta';
COMMENT ON COLUMN propostas.nome_segurado IS 'Nome completo do segurado';
COMMENT ON COLUMN propostas.cpf_segurado IS 'CPF do segurado (apenas números)';
COMMENT ON COLUMN propostas.valor_seguro IS 'Valor do seguro solicitado';
COMMENT ON COLUMN propostas.tipo_seguro IS 'Tipo de seguro (Vida, Residencial, Automotivo)';
COMMENT ON COLUMN propostas.status IS 'Status da proposta (EmAnalise, Aprovada, Rejeitada)';
COMMENT ON COLUMN propostas.data_criacao IS 'Data de criação da proposta';
COMMENT ON COLUMN propostas.data_atualizacao IS 'Data da última atualização da proposta';