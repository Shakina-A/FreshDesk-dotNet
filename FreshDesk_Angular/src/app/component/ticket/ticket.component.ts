import { Component } from '@angular/core';
import { TicketService } from '../../service/ticket.service';
@Component({
  selector: 'app-ticket',
  templateUrl: './ticket.component.html',
  styleUrls: ['./ticket.component.css']
})
export class TicketComponent {
tickets: any[] = [];

  isEditMode = false;          
  selectedTicketId!: number;  

  ticket = {
    subject: '',
    description: '',
    email: '',
    priority: 1,
    status: 2
  };

  constructor(private ts: TicketService) {}

  submitTicket() {

    if (this.isEditMode) {
      // UPDATE
      this.ts.updateTicket(this.selectedTicketId, this.ticket).subscribe({
        next: () => {
          alert('Ticket Updated Successfully!');
          this.resetForm();
          this.viewTickets();
        },
        error: () => alert('Error updating ticket')
      });

    } else {
      // CREATE
      this.ts.createTicket(this.ticket).subscribe({
        next: () => {
          alert('Ticket Created Successfully!');
          this.resetForm();
        },
        error: () => alert('Error creating ticket')
      });
    }
  }

// VIEW tickets (button click)
  viewTickets() {
    this.ts.getTickets().subscribe({
      next: data => this.tickets = data,
      error: () => alert('Error fetching tickets')
    });
  }

  //  EDIT ticket
  editTicket(t: any) {
    this.isEditMode = true;
    this.selectedTicketId = t.id;

    this.ticket = {
      subject: t.subject,
      description: t.description,
      email: '',       
      priority: t.priority,
      status: t.status
    };
  }

  // DELETE
  deleteTicket(id: number) {
    this.ts.deleteTicket(id).subscribe({
      next: () => {
        alert('Ticket Deleted');
        this.viewTickets();
      },
      error: () => alert('Delete failed')
    });
  }

  // RESET FORM
  resetForm() {
    this.ticket = {
      subject: '',
      description: '',
      email: '',
      priority: 1,
      status: 2
    };
    this.isEditMode = false;
  }

  //search by Id
  searchId!: number;
  searchById() {

  if (!this.searchId) {
    alert('Please enter ticket ID');
    return;
  }

  this.ts.getTicketById(this.searchId).subscribe({
    next: (res: any) => {
      this.tickets = [res]; 
    },
    error: () => alert('Ticket not found')
  });
}

}