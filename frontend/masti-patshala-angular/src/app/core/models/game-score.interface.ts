export interface GameScore {
  id: number;
  childId: number;
  gameId: number; // reference to a game
  score: number;
  playedAt: Date;
}
