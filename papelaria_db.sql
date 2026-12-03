CREATE DATABASE IF NOT EXISTS papelaria_db;
USE papelaria_db;

CREATE TABLE usuarios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    login VARCHAR(50) NOT NULL UNIQUE,
    senha VARCHAR(100) NOT NULL
);

CREATE TABLE clientes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    cpf VARCHAR(14) NOT NULL UNIQUE,
    telefone VARCHAR(20)
);

CREATE TABLE categorias (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(80) NOT NULL
);

CREATE TABLE fornecedores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    razao_social VARCHAR(120) NOT NULL,
    cnpj VARCHAR(18) NOT NULL UNIQUE,
    telefone VARCHAR(20)
);

CREATE TABLE produtos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    preco DECIMAL(10, 2) NOT NULL,
    estoque_atual INT NOT NULL DEFAULT 0,
    estoque_minimo INT NOT NULL DEFAULT 5,
    categoria_id INT NOT NULL,
    FOREIGN KEY (categoria_id) REFERENCES categorias(id)
);

CREATE TABLE vendas (
    id INT AUTO_INCREMENT PRIMARY KEY,
    data_venda DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    valor_total DECIMAL(10, 2) NOT NULL,
    cliente_id INT NOT NULL,
    usuario_id INT NOT NULL,
    FOREIGN KEY (cliente_id) REFERENCES clientes(id),
    FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
);

CREATE TABLE itens_venda (
    id INT AUTO_INCREMENT PRIMARY KEY,
    venda_id INT NOT NULL,
    produto_id INT NOT NULL,
    quantidade INT NOT NULL,
    preco_unitario DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (venda_id) REFERENCES vendas(id),
    FOREIGN KEY (produto_id) REFERENCES produtos(id)
);

CREATE TABLE pedidos_compra (
    id INT AUTO_INCREMENT PRIMARY KEY,
    data_pedido DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fornecedor_id INT NOT NULL,
    FOREIGN KEY (fornecedor_id) REFERENCES fornecedores(id)
);

CREATE TABLE itens_pedido_compra (
    id INT AUTO_INCREMENT PRIMARY KEY,
    pedido_id INT NOT NULL,
    produto_id INT NOT NULL,
    quantidade INT NOT NULL,
    FOREIGN KEY (pedido_id) REFERENCES pedidos_compra(id),
    FOREIGN KEY (produto_id) REFERENCES produtos(id)
);

CREATE TABLE promocoes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    descricao VARCHAR(100) NOT NULL,
    desconto_percentual DECIMAL(5, 2) NOT NULL
);

CREATE TABLE produto_promocao (
    id INT AUTO_INCREMENT PRIMARY KEY,
    produto_id INT NOT NULL,
    promocao_id INT NOT NULL,
    FOREIGN KEY (produto_id) REFERENCES produtos(id),
    FOREIGN KEY (promocao_id) REFERENCES promocoes(id)
);

CREATE TABLE produto_fornecedor (
    id INT AUTO_INCREMENT PRIMARY KEY,
    produto_id INT NOT NULL,
    fornecedor_id INT NOT NULL,
    FOREIGN KEY (produto_id) REFERENCES produtos(id),
    FOREIGN KEY (fornecedor_id) REFERENCES fornecedores(id)
);

CREATE TABLE movimentacoes_estoque (
    id INT AUTO_INCREMENT PRIMARY KEY,
    produto_id INT NOT NULL,
    tipo VARCHAR(10) NOT NULL,
    quantidade INT NOT NULL,
    data_movimento DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (produto_id) REFERENCES produtos(id)
);

-- MASSA DE TESTE
INSERT INTO usuarios (nome, login, senha) VALUES 
('Administrador', 'admin', '1234'),
('Murilo Lemes', 'murilo', '1234'),
('Gabriel Silva', 'gabriel', '1234');

INSERT INTO clientes (nome, cpf, telefone) VALUES 
('Cliente Balcão', '000.000.000-00', '(11) 99999-0000'),
('Ana Souza', '111.222.333-44', '(11) 98888-1111'),
('Carlos Mendes', '555.666.777-88', '(11) 97777-2222');

INSERT INTO categorias (nome) VALUES 
('Material Escolar'),
('Escritório'),
('Informática');

INSERT INTO fornecedores (razao_social, cnpj, telefone) VALUES 
('Distribuidora Papel & Cia', '12.345.678/0001-90', '(11) 3333-4444'),
('Suprimentos Tech Ltda', '98.765.432/0001-10', '(11) 2222-5555');

INSERT INTO produtos (nome, preco, estoque_atual, estoque_minimo, categoria_id) VALUES 
('Caderno Universitário 10 Matérias', 24.90, 50, 10, 1),
('Caneta Esferográfica Azul', 2.50, 120, 20, 1),
('Resma Papel A4 500 Folhas', 28.00, 8, 10, 2),
('Cartucho Tinta Preta HP', 89.90, 3, 5, 3);

INSERT INTO promocoes (descricao, desconto_percentual) VALUES 
('Volta às Aulas', 10.00),
('Queima de Estoque', 15.00);

INSERT INTO produto_promocao (produto_id, promocao_id) VALUES (1, 1), (2, 1);
INSERT INTO produto_fornecedor (produto_id, fornecedor_id) VALUES (1, 1), (2, 1), (3, 1), (4, 2);

INSERT INTO pedidos_compra (fornecedor_id) VALUES (1);
INSERT INTO itens_pedido_compra (pedido_id, produto_id, quantidade) VALUES (1, 1, 30);

INSERT INTO vendas (valor_total, cliente_id, usuario_id) VALUES (49.80, 2, 1);
INSERT INTO itens_venda (venda_id, produto_id, quantidade, preco_unitario) VALUES (1, 1, 2, 24.90);

INSERT INTO movimentacoes_estoque (produto_id, tipo, quantidade) VALUES (1, 'SAIDA', 2);