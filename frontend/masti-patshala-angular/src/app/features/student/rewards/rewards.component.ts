import { Component, OnInit } from '@angular/core';

interface Badge {
  id: number;
  name: string;
  description: string;
  icon: string;
  earned: boolean;
  earnedDate?: Date;
  color: string;
}

@Component({
  selector: 'app-rewards',
  standalone: false,
  templateUrl: './rewards.component.html',
  styleUrls: ['./rewards.component.scss']
})
export class RewardsComponent implements OnInit {
  studentName = 'Leo';
  totalPoints = 850;

  badges: Badge[] = [
    {
      id: 1,
      name: 'Math Wizard',
      description: 'Completed 5 math quizzes with a perfect score.',
      icon: '🧙‍♂️',
      earned: true,
      earnedDate: new Date(Date.now() - 500000000),
      color: 'bg-primary-500'
    },
    {
      id: 2,
      name: 'Space Explorer',
      description: 'Finished the Solar System course.',
      icon: '👨‍🚀',
      earned: true,
      earnedDate: new Date(),
      color: 'bg-secondary'
    },
    {
      id: 3,
      name: 'Reading Champion',
      description: 'Read 10 complete stories.',
      icon: '📚',
      earned: false,
      color: 'bg-gray-300' // locked state color handled in class
    },
    {
      id: 4,
      name: 'Dino Specialist',
      description: 'Passed the History of Dinosaurs exam.',
      icon: '🦖',
      earned: false,
      color: 'bg-gray-300'
    },
    {
      id: 5,
      name: '7-Day Streak',
      description: 'Logged in and learned for 7 days in a row.',
      icon: '🔥',
      earned: false,
      color: 'bg-gray-300'
    }
  ];

  constructor() {}

  ngOnInit(): void {}
}
