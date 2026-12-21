using System.Collections;
using UnityEngine;

public class SwitchSequencePuzzle : MonoBehaviour
{
    [SerializeField] private SequenceSwitch[] correctOrder;
    [SerializeField] private DoorController[] doors;

    public bool IsSolved { get; private set; }
    private int progress;
    private bool resetting;

    public bool IsBusy => resetting;

    public void Press(SequenceSwitch pressed)
    {
        if (IsSolved || resetting || correctOrder == null || correctOrder.Length == 0) return;

        if (correctOrder[progress] == pressed)
        {
            pressed.SetLit(true);
            progress++;
            Sfx.Play(Sfx.Id.Switch);

            if (progress >= correctOrder.Length)
            {
                IsSolved = true;
                GameFlow.Toast("Sequence accepted");
                foreach (DoorController door in doors)
                {
                    if (door != null) door.Open();
                }
            }

            return;
        }

        StartCoroutine(ResetRoutine(pressed));
    }

    private IEnumerator ResetRoutine(SequenceSwitch pressed)
    {
        resetting = true;
        Sfx.Play(Sfx.Id.Error);
        GameFlow.Toast("Wrong sequence - reset");

        pressed.SetLit(true);
        foreach (SequenceSwitch s in correctOrder) s.SetError(true);

        yield return new WaitForSeconds(0.6f);

        foreach (SequenceSwitch s in correctOrder)
        {
            s.SetError(false);
            s.SetLit(false);
        }

        progress = 0;
        resetting = false;
    }
}
