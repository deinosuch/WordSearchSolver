import { Component } from '@angular/core';
import { Wordsearch } from './wordsearch';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms'; // ✅ add this

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrls: ['./app.scss'],
  standalone: true,
  imports: [CommonModule, FormsModule], // ✅ add FormsModule here
})
export class App {
  title() {
    return 'WordSearch Solver';
  }

  gridText: string = ''; // user enters grid text here
  wordsText: string = ''; // user enters words text here
  result: string = '';

  constructor(private solver: Wordsearch) {}

  solve() {
    const grid = this.gridText
      .trim()
      .split('\n')
      .map((line) => line.trim().toUpperCase()); // convert to array of strings
    const words = this.wordsText
      .trim()
      .split('\n')
      .map((word) => word.trim().toUpperCase())
      .filter(Boolean);

    this.solver.solve(grid, words).subscribe({
      next: (res) => (this.result = res.result),
      error: (err) => console.error(err),
    });
  }
}
