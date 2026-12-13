public class DeadBodyInteractable : Interactable
{
    public override void Interact()
    {
        transform.root.gameObject.SetActive(false);
    }
        
}
