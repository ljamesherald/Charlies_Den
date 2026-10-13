import { Link } from "react-router";
import { StatusMessage } from "../components/StatusMessage";

export function NotFoundPage() {
  return (
    <StatusMessage title="There's no page at this address" action={<Link to="/">Browse all plants</Link>}>
      Check the link, or start from the full catalog.
    </StatusMessage>
  );
}
