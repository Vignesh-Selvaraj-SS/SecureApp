import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UsersComponent } from './users.component';
import { UsersService } from './users.service';

@NgModule({
  declarations: [UsersComponent],
  imports: [CommonModule, FormsModule],
  providers: [UsersService],
  exports: [UsersComponent]
})
export class UsersModule {}
