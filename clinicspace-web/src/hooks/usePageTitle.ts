import { useEffect } from 'react'

/** Each page has its own title so screen reader users know which page has loaded. */
export function usePageTitle(title: string) {
  useEffect(() => {
    document.title = `${title} - MPFT Clinic Space`
  }, [title])
}
