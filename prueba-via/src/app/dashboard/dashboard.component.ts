import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../service/dashboard.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent {
 totalPeliculas = 0;
  totalSalas = 0;
  totalSalasDisponibles = 0;


   constructor(private dashboardService: DashboardService) {}

   ngOnInit(): void {

    this.dashboardService.getTotalPeliculas().subscribe(data => {
      this.totalPeliculas = data.length;
    });

    this.dashboardService.getTotalSalas().subscribe(data => {
      this.totalSalas = data.length;
      this.totalSalasDisponibles = data.filter(s => s.disponible).length;
    });

  }

}
