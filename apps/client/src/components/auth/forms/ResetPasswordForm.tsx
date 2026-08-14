import { Mail } from "lucide-react"

import { FormField } from "@/components/ui/form-field"
import { AuthLegalNote, AuthSwitch } from "../SocialAuth"
import { Button } from "@/components/ui/button"

const ResetPasswordForm = ({ onSwitchToLogin }: { onSwitchToLogin: () => void }) => {
  return (
    <div className="mt-6">

      <form className="space-y-5" onSubmit={(event) => event.preventDefault()}>
        <FormField
          label="Email"
          name="email"
          type="email"
          autoComplete="email"
          placeholder="you@example.com"
          required
        />

        <Button type="submit" size="lg" className="w-full">
          <Mail aria-hidden="true" />
          Send reset link
        </Button>

        <div className="space-y-3 border-t border-border-ui pt-5">
          <AuthSwitch
            question="Remembered your password?"
            action="Back to log in"
            onAction={onSwitchToLogin}
          />
          <AuthLegalNote />
        </div>
      </form>
    </div>
  )
}

export default ResetPasswordForm