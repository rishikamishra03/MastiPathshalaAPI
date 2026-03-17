export interface QuizQuestion {
  id: number;
  quizId: number;
  questionText: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctOption: string; // e.g., 'A', 'B', 'C', 'D'
}
