import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { environment } from '../environments/environment';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  title = 'Customer Support RAG';
  subject = 'Password reset help';
  email = 'samir.haddad@contoso.com';
  message = 'How do I reset my password?';
  ticket: any = null;
  workers: any[] = [];
  busy = signal(false);
  error = signal('');
  apiOnline = signal<boolean | null>(null);

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.http.get(environment.apiBaseUrl + '/health', { responseType: 'text' }).subscribe({
      next: () => this.apiOnline.set(true),
      error: () => this.apiOnline.set(false)
    });
    this.http.get<any[]>(environment.apiBaseUrl + '/api/workers').subscribe(w => this.workers = w);
  }

  start() {
    this.busy.set(true); this.error.set('');
    this.http.post(environment.apiBaseUrl + '/api/tickets', { subject: this.subject, requesterEmail: this.email }).subscribe({
      next: t => { this.ticket = t; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }

  ask() {
    if (!this.ticket) return;
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + `/api/tickets/${this.ticket.id}/messages`, { message: this.message }).subscribe({
      next: t => { this.ticket = t; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }

  escalate() {
    if (!this.ticket) return;
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + `/api/tickets/${this.ticket.id}/escalate`, {}).subscribe({
      next: (r: any) => { this.ticket = { ...this.ticket, status: r.status, paymentId: r.payment?.paymentId }; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }

  statusLabel(status: any): string {
    if (status === 0 || status === 'Open') return 'Open';
    if (status === 1 || status === 'WaitingPayment') return 'WaitingPayment';
    if (status === 2 || status === 'Resolved') return 'Resolved';
    return String(status ?? '');
  }

  confirmPay() {
    if (!this.ticket) return;
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + `/api/tickets/${this.ticket.id}/confirm-payment`, {}).subscribe({
      next: t => { this.ticket = t; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
}
