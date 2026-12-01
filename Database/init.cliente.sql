

-- PROJETO: CADASTRO DE CLIENTES
-- BANCO: cadastro_clientes


CREATE TABLE cliente (
    id_cliente INTEGER GENERATED ALWAYS AS IDENTITY,
    nome VARCHAR(100) NOT NULL,
    cpf VARCHAR(11) NOT NULL,
    email VARCHAR(150) NOT NULL,
    telefone VARCHAR(15),
    data_nascimento DATE,
    ativo BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT pk_cliente PRIMARY KEY (id_cliente),

    CONSTRAINT uq_cliente_cpf UNIQUE (cpf),

    CONSTRAINT uq_cliente_email UNIQUE (email)
);

INSERT INTO cliente
(nome, cpf, email, telefone, data_nascimento, ativo)
VALUES
('Ana Martins', '00000000001', 'ana@example.com', '16900001001', '2000-05-12', TRUE),
('Bruno Oliveira', '00000000002', 'bruno@example.com', '16900001002', '1998-08-20', TRUE),
('Carla Mendes', '00000000003', 'carla@example.com', '16900001003', '2002-03-15', TRUE),
('Diego Ferreira', '00000000004', 'diego@example.com', '16900001004', '1995-11-25', TRUE),
('Fernanda Costa', '00000000005', 'fernanda@example.com', '16900001005', '1999-07-10', FALSE);



SELECT * FROM cliente ORDER BY id_cliente;