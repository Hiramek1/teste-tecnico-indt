-- Índices para otimização de consultas na tabela propostas

-- Índice para busca por CPF do segurado
CREATE INDEX idx_propostas_cpf ON propostas (cpf_segurado);

-- Índice para busca por status da proposta
CREATE INDEX idx_propostas_status ON propostas (status);

-- Comentários dos índices
COMMENT ON INDEX idx_propostas_cpf IS 'Índice para otimizar buscas por CPF do segurado';
COMMENT ON INDEX idx_propostas_status IS 'Índice para otimizar buscas por status da proposta';