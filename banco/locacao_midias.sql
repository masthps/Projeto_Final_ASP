CREATE DATABASE IF NOT EXISTS `locacao_midias`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `locacao_midias`;

CREATE TABLE IF NOT EXISTS `estado` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(30) NOT NULL,
  `sigla` VARCHAR(2) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `sigla_UNIQUE` (`sigla`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `cidade` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(30) NOT NULL,
  `estado_id` INT NOT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_cidade_estado_idx` (`estado_id`),
  CONSTRAINT `fk_cidade_estado`
    FOREIGN KEY (`estado_id`) REFERENCES `estado` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `cliente` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(45) NOT NULL,
  `sobrenome` VARCHAR(45) NOT NULL,
  `data_nascimento` DATE NOT NULL,
  `cpf` VARCHAR(14) NOT NULL,
  `email` VARCHAR(60) NOT NULL,
  `logradouro` VARCHAR(50) NOT NULL,
  `numero` VARCHAR(6) NOT NULL,
  `bairro` VARCHAR(30) NOT NULL,
  `cep` VARCHAR(9) NOT NULL,
  `cidade_id` INT NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `cpf_UNIQUE` (`cpf`),
  KEY `fk_cliente_cidade_idx` (`cidade_id`),
  CONSTRAINT `fk_cliente_cidade`
    FOREIGN KEY (`cidade_id`) REFERENCES `cidade` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `ator` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `nome` VARCHAR(45) NOT NULL,
  `sobrenome` VARCHAR(45) NOT NULL,
  `data_estreia` DATE NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `genero` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `descricao` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `classificacao_etaria` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `descricao` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `tipo` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `descricao` VARCHAR(45) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `classificacao_interna` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `descricao` VARCHAR(45) NOT NULL,
  `valor_aluguel` DECIMAL(15,2) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `midia` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `titulo` VARCHAR(100) NOT NULL,
  `ano_lancamento` INT NOT NULL,
  `codigo_barras` VARCHAR(13) NOT NULL,
  `duracao_em_minutos` INT NOT NULL,
  `ator_principal` INT NOT NULL,
  `ator_coadjuvante` INT NOT NULL,
  `genero_id` INT NOT NULL,
  `classificacao_etaria_id` INT NOT NULL,
  `tipo_id` INT NOT NULL,
  `classificacao_interna_id` INT NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `codigoBarras_UNIQUE` (`codigo_barras`),
  KEY `fk_midia_ator_principal_idx` (`ator_principal`),
  KEY `fk_midia_ator_coadjuvante_idx` (`ator_coadjuvante`),
  KEY `fk_midia_genero_idx` (`genero_id`),
  KEY `fk_midia_classificacao_etaria_idx` (`classificacao_etaria_id`),
  KEY `fk_midia_tipo_idx` (`tipo_id`),
  KEY `fk_midia_classificacao_interna_idx` (`classificacao_interna_id`),
  CONSTRAINT `fk_midia_ator_principal`
    FOREIGN KEY (`ator_principal`) REFERENCES `ator` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_midia_ator_coadjuvante`
    FOREIGN KEY (`ator_coadjuvante`) REFERENCES `ator` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_midia_genero`
    FOREIGN KEY (`genero_id`) REFERENCES `genero` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_midia_classificacao_etaria`
    FOREIGN KEY (`classificacao_etaria_id`) REFERENCES `classificacao_etaria` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_midia_tipo`
    FOREIGN KEY (`tipo_id`) REFERENCES `tipo` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_midia_classificacao_interna`
    FOREIGN KEY (`classificacao_interna_id`) REFERENCES `classificacao_interna` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `exemplar` (
  `codigo_interno` INT NOT NULL AUTO_INCREMENT,
  `disponivel` TINYINT(1) NOT NULL,
  `midia_id` INT NOT NULL,
  PRIMARY KEY (`codigo_interno`),
  KEY `fk_exemplar_midia_idx` (`midia_id`),
  CONSTRAINT `fk_exemplar_midia`
    FOREIGN KEY (`midia_id`) REFERENCES `midia` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `locacao` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `data_inicio` DATE NOT NULL,
  `data_fim` DATE NOT NULL,
  `cancelada` TINYINT(1) NOT NULL,
  `cliente_id` INT NOT NULL,
  PRIMARY KEY (`id`),
  KEY `fk_locacao_cliente_idx` (`cliente_id`),
  CONSTRAINT `fk_locacao_cliente`
    FOREIGN KEY (`cliente_id`) REFERENCES `cliente` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `item_locacao` (
  `locacao_id` INT NOT NULL,
  `exemplar_codigo_interno` INT NOT NULL,
  `valor` DECIMAL(15,2) NOT NULL,
  PRIMARY KEY (`locacao_id`, `exemplar_codigo_interno`),
  KEY `fk_item_locacao_exemplar_idx` (`exemplar_codigo_interno`),
  CONSTRAINT `fk_item_locacao_locacao`
    FOREIGN KEY (`locacao_id`) REFERENCES `locacao` (`id`)
    ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_item_locacao_exemplar`
    FOREIGN KEY (`exemplar_codigo_interno`) REFERENCES `exemplar` (`codigo_interno`)
    ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Dados de exemplo (seed idempotente)
INSERT IGNORE INTO `estado` (`id`, `nome`, `sigla`) VALUES
  (1, 'São Paulo', 'SP'),
  (2, 'Rio de Janeiro', 'RJ'),
  (3, 'Minas Gerais', 'MG');

INSERT IGNORE INTO `cidade` (`id`, `nome`, `estado_id`) VALUES
  (1, 'São João da Boa Vista', 1),
  (2, 'São Paulo', 1),
  (3, 'Campinas', 1);

INSERT IGNORE INTO `cliente`
  (`id`, `nome`, `sobrenome`, `data_nascimento`, `cpf`, `email`, `logradouro`, `numero`, `bairro`, `cep`, `cidade_id`)
VALUES
  (1, 'Ana', 'Silva', '1992-05-14', '111.222.333-44', 'ana.silva@email.com', 'Rua das Flores', '120', 'Centro', '13870-000', 1),
  (2, 'Bruno', 'Oliveira', '1988-11-03', '222.333.444-55', 'bruno.oliveira@email.com', 'Av. Paulista', '1500', 'Bela Vista', '01310-100', 2),
  (3, 'Carla', 'Souza', '1995-08-22', '333.444.555-66', 'carla.souza@email.com', 'Rua Barão de Jaguara', '450', 'Centro', '13015-001', 3);

INSERT IGNORE INTO `ator` (`id`, `nome`, `sobrenome`, `data_estreia`) VALUES
  (1, 'Keanu', 'Reeves', '1985-01-01'),
  (2, 'Carrie-Anne', 'Moss', '1989-01-01'),
  (3, 'Leonardo', 'DiCaprio', '1991-01-01'),
  (4, 'Morgan', 'Freeman', '1971-01-01'),
  (5, 'Tim', 'Robbins', '1984-01-01');

INSERT IGNORE INTO `genero` (`id`, `descricao`) VALUES
  (1, 'Ação'),
  (2, 'Ficção Científica'),
  (3, 'Drama'),
  (4, 'Comédia');

INSERT IGNORE INTO `classificacao_etaria` (`id`, `descricao`) VALUES
  (1, 'Livre'),
  (2, '12 anos'),
  (3, '14 anos'),
  (4, '16 anos');

INSERT IGNORE INTO `tipo` (`id`, `descricao`) VALUES
  (1, 'DVD'),
  (2, 'Blu-ray'),
  (3, 'VHS');

INSERT IGNORE INTO `classificacao_interna` (`id`, `descricao`, `valor_aluguel`) VALUES
  (1, 'Lançamento', 12.00),
  (2, 'Catálogo', 7.50),
  (3, 'Promoção', 4.50);

INSERT IGNORE INTO `midia`
  (`id`, `titulo`, `ano_lancamento`, `codigo_barras`, `duracao_em_minutos`, `ator_principal`, `ator_coadjuvante`, `genero_id`, `classificacao_etaria_id`, `tipo_id`, `classificacao_interna_id`)
VALUES
  (1, 'Matrix', 1999, '7890000000001', 136, 1, 2, 2, 3, 2, 2),
  (2, 'A Origem', 2010, '7890000000002', 148, 3, 1, 2, 3, 2, 1),
  (3, 'Um Sonho de Liberdade', 1994, '7890000000003', 142, 5, 4, 3, 4, 1, 3),
  (4, 'John Wick', 2014, '7890000000004', 101, 1, 2, 1, 4, 2, 1);

INSERT IGNORE INTO `exemplar` (`codigo_interno`, `disponivel`, `midia_id`) VALUES
  (1, 0, 1),
  (2, 1, 1),
  (3, 0, 2),
  (4, 1, 2),
  (5, 1, 3),
  (6, 1, 3),
  (7, 1, 4),
  (8, 1, 4);

INSERT IGNORE INTO `locacao` (`id`, `data_inicio`, `data_fim`, `cancelada`, `cliente_id`) VALUES
  (1, CURDATE(), DATE_ADD(CURDATE(), INTERVAL 3 DAY), 0, 1),
  (2, DATE_SUB(CURDATE(), INTERVAL 5 DAY), DATE_SUB(CURDATE(), INTERVAL 2 DAY), 1, 2);

INSERT IGNORE INTO `item_locacao` (`locacao_id`, `exemplar_codigo_interno`, `valor`) VALUES
  (1, 1, 7.50),
  (1, 3, 12.00),
  (2, 5, 4.50);
