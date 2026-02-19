import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class TicketService {

  
  private baseUrl = 'http://localhost:5135/api/ticket';

  constructor(private http: HttpClient) { }

  // GET ALL
  getTickets() {
    return this.http.get<any[]>(`${this.baseUrl}`);
  }

  // CREATE
  createTicket(ticket: any) {
    return this.http.post(`${this.baseUrl}`, ticket);
  }

  // UPDATE
  updateTicket(id: number, data: any) {
    return this.http.put(`${this.baseUrl}/${id}`, data);
  }

  // DELETE
  deleteTicket(id: number) {
    return this.http.delete(`${this.baseUrl}/${id}`);
  }

  // SEARCH BY ID
  getTicketById(id: number) {
    return this.http.get<any>(`${this.baseUrl}/${id}`);
  }
}