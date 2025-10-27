import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class Wordsearch {
  private apiUrl = 'http://localhost:5155/api/wordsearch/solve';

  constructor(private http: HttpClient) { }

  solve(grid: string[], words: string[]) {
    return this.http.post<{ result: string }>(this.apiUrl, { grid, words });
  }
}
