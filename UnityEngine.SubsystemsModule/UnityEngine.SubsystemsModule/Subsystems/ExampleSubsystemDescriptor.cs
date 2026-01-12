using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Subsystems
{
	// Token: 0x0200001B RID: 27
	public class ExampleSubsystemDescriptor : IntegratedSubsystemDescriptor<ExampleSubsystem>
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000037A3 File Offset: 0x000019A3
		public bool supportsEditorMode
		{
			get
			{
				return ExampleSubsystemDescriptor.get_supportsEditorModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000037F3 File Offset: 0x000019F3
		public bool disableBackbufferMSAA
		{
			get
			{
				return ExampleSubsystemDescriptor.get_disableBackbufferMSAADelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00003805 File Offset: 0x00001A05
		public bool stereoscopicBackbuffer
		{
			get
			{
				return ExampleSubsystemDescriptor.get_stereoscopicBackbufferDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00003817 File Offset: 0x00001A17
		public bool usePBufferEGL
		{
			get
			{
				return ExampleSubsystemDescriptor.get_usePBufferEGLDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x04000039 RID: 57
		private static readonly ExampleSubsystemDescriptor.get_supportsEditorModeDelegate get_supportsEditorModeDelegateField = IL2CPP.ResolveICall<ExampleSubsystemDescriptor.get_supportsEditorModeDelegate>("UnityEngine.Subsystems.ExampleSubsystemDescriptor::get_supportsEditorMode");

		// Token: 0x0400003A RID: 58
		private static readonly ExampleSubsystemDescriptor.get_disableBackbufferMSAADelegate get_disableBackbufferMSAADelegateField = IL2CPP.ResolveICall<ExampleSubsystemDescriptor.get_disableBackbufferMSAADelegate>("UnityEngine.Subsystems.ExampleSubsystemDescriptor::get_disableBackbufferMSAA");

		// Token: 0x0400003B RID: 59
		private static readonly ExampleSubsystemDescriptor.get_stereoscopicBackbufferDelegate get_stereoscopicBackbufferDelegateField = IL2CPP.ResolveICall<ExampleSubsystemDescriptor.get_stereoscopicBackbufferDelegate>("UnityEngine.Subsystems.ExampleSubsystemDescriptor::get_stereoscopicBackbuffer");

		// Token: 0x0400003C RID: 60
		private static readonly ExampleSubsystemDescriptor.get_usePBufferEGLDelegate get_usePBufferEGLDelegateField = IL2CPP.ResolveICall<ExampleSubsystemDescriptor.get_usePBufferEGLDelegate>("UnityEngine.Subsystems.ExampleSubsystemDescriptor::get_usePBufferEGL");

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000096 RID: 150
		private delegate bool get_supportsEditorModeDelegate(IntPtr @this);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000098 RID: 152
		private delegate bool get_disableBackbufferMSAADelegate(IntPtr @this);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x0600009A RID: 154
		private delegate bool get_stereoscopicBackbufferDelegate(IntPtr @this);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x0600009C RID: 156
		private delegate bool get_usePBufferEGLDelegate(IntPtr @this);
	}
}
