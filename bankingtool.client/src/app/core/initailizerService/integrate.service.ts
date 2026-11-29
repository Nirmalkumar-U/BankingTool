import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, Observable, shareReplay, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class IntegrateService {
  // Use the Angular development proxy so AppSettings is same-origin.
  private apiBaseUrl = '';

  constructor(private http: HttpClient) { }

  getAppConfiguration(): Observable<any> {
    return this.http.get<any>(`${this.apiBaseUrl}/AppSettings`, { 
        headers: this.getWebAppApiHeaders(),
      withCredentials: true 
    });
  }

  getResponse(data: any): Observable<any> {
    return this.http.post<any>(`${this.apiBaseUrl}/AppSettings`, data, {
      headers: this.getWebAppApiHeaders(),
      withCredentials: true
    });
  }

  getWebAppApiHeaders() {
    let headers = new HttpHeaders();
    headers = headers.append('skip', 'true');
    headers = headers.append('Content-Type', 'application/json');
    return headers;
  }
}
