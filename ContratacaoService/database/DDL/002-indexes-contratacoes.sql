-- Índices para otimização de consultas na tabela contratacoes

-- Índice para busca por proposta_id
CREATE INDEX idx_contratacoes_proposta_id ON contratacoes (proposta_id);

-- Índice para busca por número do contrato (já único, mas pode otimizar buscas)
CREATE INDEX idx_contratacoes_numero_contrato ON contratacoes (numero_contrato);

-- Índice para busca por status do contrato
CREATE INDEX idx_contratacoes_status ON contratacoes (status_contrato);

-- Comentários dos índices
COMMENT ON INDEX idx_contratacoes_proposta_id IS 'Índice para otimizar buscas por ID da proposta';
COMMENT ON INDEX idx_contratacoes_numero_contrato IS 'Índice para otimizar buscas por número do contrato';
COMMENT ON INDEX idx_contratacoes_status IS 'Índice para otimizar buscas por status do contrato';