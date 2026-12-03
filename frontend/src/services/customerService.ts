export type CreateCustomerRequest = {
  name: string
  phone: string
  zipCode: string
  street: string
  neighborhood: string
  city: string
  state: string
  number: string
  complement: string | null
}

export type Customer = {
  id: number
  name: string
  phone: string
  zipCode: string
  street: string
  neighborhood: string
  city: string
  state: string
  number: string
  complement: string | null
  createdAt: string
}

type ValidationProblem = {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

async function getErrorMessage(response: Response) {
  let problem: ValidationProblem | null = null

  try {
    problem = await response.json() as ValidationProblem
  } catch {
    // Algumas respostas de erro podem não ter corpo JSON.
  }

  const validationMessages = Object.values(problem?.errors ?? {}).flat()

  if (validationMessages.length > 0) {
    return validationMessages.join(' ')
  }

  if (problem?.detail) {
    return problem.detail
  }

  if (problem?.title) {
    return problem.title
  }

  return 'Não foi possível cadastrar o cliente. Tente novamente.'
}

export async function createCustomer(customer: CreateCustomerRequest) {
  const response = await fetch('/api/customers', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify(customer),
  })

  if (!response.ok) {
    throw new Error(await getErrorMessage(response))
  }
}

export async function getCustomers(): Promise<Customer[]> {
  const response = await fetch('/api/customers')

  if (!response.ok) {
    throw new Error('Não foi possível carregar os clientes. Tente novamente.')
  }

  return await response.json() as Customer[]
}
