// Matches CurrentUserResponse in ClinicSpace.Api/Dtos.
export type Role = 'Requester' | 'Admin'

export interface CurrentUser {
  id: number
  fullName: string
  email: string
  role: Role
}
