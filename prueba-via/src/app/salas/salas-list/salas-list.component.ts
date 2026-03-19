import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { SalaService } from '../../service/sala.service';

@Component({
  selector: 'app-salas-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './salas-list.component.html',
  styleUrl: './salas-list.component.css'
})
export class SalasListComponent implements OnInit{
  salas: any[] = [];

  constructor(
    private salaService: SalaService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadSalas();
  }

  loadSalas() {
    this.salaService.getAll().subscribe(data => {
      this.salas = data;
    });
  }

  nueva() {
    this.router.navigate(['/salas/nueva']);
  }

  editar(id: number) {
    this.router.navigate(['/salas/editar', id]);
  }
}
