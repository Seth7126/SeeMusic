using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Subsystems
{
	// Token: 0x02000020 RID: 32
	public class ExampleSubsystem : IntegratedSubsystem<ExampleSubsystemDescriptor>
	{
		// Token: 0x0600009D RID: 157 RVA: 0x00003829 File Offset: 0x00001A29
		public void PrintExample()
		{
			ExampleSubsystem.PrintExampleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0000385B File Offset: 0x00001A5B
		public bool GetBool()
		{
			return ExampleSubsystem.GetBoolDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0400003D RID: 61
		private static readonly ExampleSubsystem.PrintExampleDelegate PrintExampleDelegateField = IL2CPP.ResolveICall<ExampleSubsystem.PrintExampleDelegate>("UnityEngine.Subsystems.ExampleSubsystem::PrintExample");

		// Token: 0x0400003E RID: 62
		private static readonly ExampleSubsystem.GetBoolDelegate GetBoolDelegateField = IL2CPP.ResolveICall<ExampleSubsystem.GetBoolDelegate>("UnityEngine.Subsystems.ExampleSubsystem::GetBool");

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000A1 RID: 161
		private delegate void PrintExampleDelegate(IntPtr @this);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000A3 RID: 163
		private delegate bool GetBoolDelegate(IntPtr @this);
	}
}
