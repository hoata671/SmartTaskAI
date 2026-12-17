import { useEffect } from 'react'

export function usePageTitle(title) {
  useEffect(() => {
    document.title = title ? `${title} | SmartTask AI` : 'SmartTask AI'
  }, [title])
}
