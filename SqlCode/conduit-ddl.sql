-- Run database drop/create while connected to a maintenance DB (e.g., postgres)
DROP DATABASE IF EXISTS conduit WITH (FORCE);
CREATE DATABASE conduit;

\connect conduit

CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TABLE users (
    id UUID NOT NULL DEFAULT gen_random_uuid(),
    username VARCHAR(25) NOT NULL,
    email VARCHAR(254) NOT NULL,
    password_hash VARCHAR(254) NOT NULL,
    image VARCHAR(2048) NULL,
    bio VARCHAR(500) NULL,
    CONSTRAINT pk_users PRIMARY KEY (id),
    CONSTRAINT uq_users_username UNIQUE (username),
    CONSTRAINT uq_users_email UNIQUE (email)
);

CREATE TABLE tags (
    tag VARCHAR(50) NOT NULL,
    CONSTRAINT pk_tags PRIMARY KEY (tag)
);

CREATE TABLE followers (
    follower_id UUID NOT NULL,
    followed_id UUID NOT NULL,
    CONSTRAINT pk_followers PRIMARY KEY (follower_id, followed_id),
    CONSTRAINT fk_followers_follower FOREIGN KEY (follower_id)
        REFERENCES users (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION,
    CONSTRAINT fk_followers_followed FOREIGN KEY (followed_id)
        REFERENCES users (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION,
    CONSTRAINT ck_followers_not_self CHECK (follower_id <> followed_id)
);

CREATE TABLE articles (
    id UUID NOT NULL DEFAULT gen_random_uuid(),
    title VARCHAR(65) NOT NULL,
    slug VARCHAR(100) NOT NULL,
    description VARCHAR(160) NOT NULL,
    body TEXT NOT NULL,
    author_id UUID NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT clock_timestamp(),
    updated_at TIMESTAMPTZ NULL,
    CONSTRAINT pk_articles PRIMARY KEY (id),
    CONSTRAINT uq_articles_slug UNIQUE (slug),
    CONSTRAINT fk_articles_author_id FOREIGN KEY (author_id)
        REFERENCES users (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION
);

CREATE TABLE article_tags (
    article_id UUID NOT NULL,
    tag VARCHAR(50) NOT NULL,
    CONSTRAINT pk_article_tags PRIMARY KEY (article_id, tag),
    CONSTRAINT fk_article_tags_article_id FOREIGN KEY (article_id)
        REFERENCES articles (id)
        ON DELETE CASCADE
        ON UPDATE NO ACTION,
    CONSTRAINT fk_article_tags_tag_id FOREIGN KEY (tag)
        REFERENCES tags (tag)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION
);

CREATE TABLE user_favourites (
    user_id UUID NOT NULL,
    article_id UUID NOT NULL,
    CONSTRAINT pk_user_favourites PRIMARY KEY (user_id, article_id),
    CONSTRAINT fk_user_favourites_user_id FOREIGN KEY (user_id)
        REFERENCES users (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION,
    CONSTRAINT fk_user_favourites_article_id FOREIGN KEY (article_id)
        REFERENCES articles (id)
        ON DELETE CASCADE
        ON UPDATE NO ACTION
);

CREATE TABLE comments (
    id UUID NOT NULL DEFAULT gen_random_uuid(),
    created_at TIMESTAMPTZ NOT NULL DEFAULT clock_timestamp(),
    updated_at TIMESTAMPTZ NULL,
    body TEXT NOT NULL,
    author_id UUID NOT NULL,
    article_id UUID NOT NULL,
    CONSTRAINT pk_comments PRIMARY KEY (id),
    CONSTRAINT fk_comments_author_id FOREIGN KEY (author_id)
        REFERENCES users (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION,
    CONSTRAINT fk_comments_article_id FOREIGN KEY (article_id)
        REFERENCES articles (id)
        ON DELETE CASCADE
        ON UPDATE NO ACTION
);

CREATE INDEX ix_articles_created_at
    ON articles (created_at DESC);

CREATE INDEX ix_articles_author_id_created_at
    ON articles (author_id, created_at DESC);

CREATE INDEX ix_article_tags_tag
    ON article_tags (tag, article_id);

CREATE INDEX ix_user_favourites_article_id
    ON user_favourites (article_id, user_id);

CREATE INDEX ix_comments_article_id
    ON comments (article_id, created_at);

CREATE INDEX ix_user_favourites_user_id
    ON user_favourites (user_id, article_id);
