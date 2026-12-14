
CREATE UNIQUE INDEX IF NOT EXISTS
    uq_games_users_pair
ON table_games_users (id_user, id_game);
