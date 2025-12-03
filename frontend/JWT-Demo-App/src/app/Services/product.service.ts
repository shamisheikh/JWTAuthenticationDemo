import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  constructor(private http: HttpClient) { }
  private apiUrl = 'https://localhost:7004/api/Auth'; // change to your API base

  getProducts(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/products`,{ withCredentials: true });
  }
}
