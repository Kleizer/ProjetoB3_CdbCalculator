import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CdbService {
  private apiUrl = `${environment.apiUrl}/api/Cdb/calculate`;

  constructor(private http: HttpClient) { }

  calcular(initialValue: number, months: number): Observable<any> {
    return this.http.post(this.apiUrl, { initialValue, months });
  }
}
