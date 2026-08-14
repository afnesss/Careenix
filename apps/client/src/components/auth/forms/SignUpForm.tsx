import { ArrowRight } from 'lucide-react'

import { Button } from '@/components/ui/button'
import { FormField } from '@/components/ui/form-field'
import { PasswordField } from '../PasswordField'
import { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton } from '../SocialAuth'

function SignUpForm({ onSwitchToLogin }: { onSwitchToLogin: () => void }) {
  return (
    <div className="mt-6">
      <GoogleAuthButton label="Sign up with Google" />
      <AuthDivider />

      <form className="space-y-4" onSubmit={(event) => event.preventDefault()}>
        <FormField
          label="Name"
          name="name"
          type="text"
          autoComplete="name"
          placeholder="Your Name"
          required
        />

        <FormField
          label="Email"
          name="email"
          type="email"
          autoComplete="email"
          placeholder="you@example.com"
          required
        />

        <FormField
          label="Password"
          control={PasswordField}
          name="password"
          autoComplete="new-password"
          placeholder="At least 8 characters"
          minLength={8}
          required
          hint="Use at least 8 characters, with a number or a symbol."
        />

        <FormField
          label="Confirm password"
          control={PasswordField}
          name="confirmPassword"
          autoComplete="new-password"
          placeholder="Repeat your password"
          minLength={8}
          required
        />

        <Button type="submit" size="lg" className="w-full">
          Create account
          <ArrowRight aria-hidden="true" />
        </Button>

        <div className="space-y-3 border-t border-border-ui pt-5">
          <AuthSwitch
            question="Already have an account?"
            action="Log in"
            onAction={onSwitchToLogin}
          />
          <AuthLegalNote />
        </div>
      </form>
    </div>
  )
}

export { SignUpForm }
