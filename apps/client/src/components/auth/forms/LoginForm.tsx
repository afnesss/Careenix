import { LogIn } from 'lucide-react'

import { Button } from '@/components/ui/button'
import { FormField } from '@/components/ui/form-field'
import { cn } from '@/lib/utils'
import { authLinkClasses } from '../authClasses'
import { PasswordField } from '../PasswordField'
import { AuthDivider, AuthLegalNote, AuthSwitch, GoogleAuthButton } from '../SocialAuth'

function LoginForm({ onSwitchToSignUp, onSwitchToResetPassword }: { onSwitchToSignUp: () => void, onSwitchToResetPassword: () => void }) {
  return (
    <div className="mt-6">
      <GoogleAuthButton label="Continue with Google" />
      <AuthDivider />

      <form className="space-y-5" onSubmit={(event) => event.preventDefault()}>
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
          autoComplete="current-password"
          placeholder="Your password"
          required
          action={
            <button type="button" className={cn(authLinkClasses, 'text-sm')} onClick={onSwitchToResetPassword}>
              Forgot password?
            </button>
          }
        />

        <Button type="submit" size="lg" className="w-full">
          <LogIn aria-hidden="true" />
          Log in
        </Button>

        <div className="space-y-3 border-t border-border-ui pt-5">
          <AuthSwitch
            question="Don't have an account?"
            action="Sign up"
            onAction={onSwitchToSignUp}
          />
          <AuthLegalNote />
        </div>
      </form>
    </div>
  )
}

export { LoginForm }
