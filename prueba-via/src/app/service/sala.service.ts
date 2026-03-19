import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SalaService {

  private apiUrl = 'https://localhost:7223/sala';

  constructor(private http: HttpClient) {}

  getAll(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  create(sala: any): Observable<any> {
    return this.http.post(this.apiUrl, sala);
  }

  update(id: number, sala: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, sala);
  }
}

