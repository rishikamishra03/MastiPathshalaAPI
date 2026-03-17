import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { QuizService, Quiz } from '../../../core/services/quiz.service';
import { AuthService } from '../../../core/services/auth.service';

interface Question {
  id: string;
  text: string;
  options: string[];
  correctAnswer: string;
}

@Component({
  selector: 'app-quiz',
  standalone: false,
  templateUrl: './quiz.component.html',
  styleUrls: ['./quiz.component.scss']
})
export class QuizComponent implements OnInit {
  quizId: string | null = null;
  quiz: Quiz | null = null;
  questions: Question[] = [];
  
  currentQuestionIndex = 0;
  selectedOption: string | null = null;
  isAnswerChecked = false;
  score = 0;
  quizCompleted = false;
  isLoading = true;

  constructor(
    private route: ActivatedRoute, 
    private router: Router,
    private quizService: QuizService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
       this.quizId = params.get('id');
       if (this.quizId) {
         this.loadQuiz(this.quizId);
       }
    });
  }

  loadQuiz(id: string): void {
    this.quizService.getQuizById(id).subscribe((quiz: any) => {
      this.quiz = quiz;
      this.questions = (quiz.questions || []).map((q: any) => ({
        id: q.id,
        text: q.questionText,
        options: JSON.parse(q.optionsJson || '[]'),
        correctAnswer: q.correctAnswer
      }));
      this.isLoading = false;
    });
  }

  selectOption(option: string): void {
    if (!this.isAnswerChecked) {
      this.selectedOption = option;
    }
  }

  checkAnswer(): void {
    if (this.selectedOption === null) return;
    
    this.isAnswerChecked = true;
    if (this.selectedOption === this.questions[this.currentQuestionIndex].correctAnswer) {
      this.score++;
    }
  }

  nextQuestion(): void {
    if (this.currentQuestionIndex < this.questions.length - 1) {
      this.currentQuestionIndex++;
      this.selectedOption = null;
      this.isAnswerChecked = false;
    } else {
      this.submitResults();
    }
  }

  submitResults(): void {
    if (!this.quizId) return;
    
    const payload = {
      score: this.score,
      maxScore: this.questions.length,
      answers: [] // Optional: track individual answers
    };

    this.quizService.submitQuizAttempt(this.quizId, payload).subscribe(() => {
      this.quizCompleted = true;
    }, () => {
      // Still show completion even if save fails for demo
      this.quizCompleted = true;
    });
  }

  finishQuiz(): void {
    // Navigate to rewards or back to course
    this.router.navigate(['/student/rewards']);
  }
  
  get progressPercentage(): number {
    return ((this.currentQuestionIndex) / this.questions.length) * 100;
  }
}
