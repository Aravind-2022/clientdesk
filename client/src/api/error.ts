import axios from 'axios'

type ProblemDetails = { title?: string; detail?: string; errors?: Record<string, string[]> }

export function errorMessage(err: unknown): string {
  if (axios.isAxiosError<ProblemDetails>(err)) {
    if (!err.response) return 'Cannot reach the server. Check your connection and try again.'
    const problem = err.response.data
    const firstFieldError = problem?.errors ? Object.values(problem.errors).flat()[0] : undefined
    return firstFieldError ?? problem?.detail ?? problem?.title ?? 'The request failed.'
  }
  return 'Something went wrong.'
}