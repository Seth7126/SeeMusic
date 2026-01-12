using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace ForieroEngine.MIDIUnified.Synthesizer
{
	// Token: 0x020000F0 RID: 240
	public class ISynthRecorder : Il2CppObjectBase
	{
		// Token: 0x06001070 RID: 4208 RVA: 0x0004A78C File Offset: 0x0004898C
		[CallerCount(0)]
		public unsafe virtual void StartRecording(AudioClip bgClip = null, float volume = 1f, float speed = 1f, int semitone = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bgClip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref speed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref semitone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISynthRecorder.NativeMethodInfoPtr_StartRecording_Public_Abstract_Virtual_New_Void_AudioClip_Single_Single_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0004A82C File Offset: 0x00048A2C
		[CallerCount(0)]
		public unsafe virtual void StopRecording()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISynthRecorder.NativeMethodInfoPtr_StopRecording_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0004A87C File Offset: 0x00048A7C
		// Note: this type is marked as 'beforefieldinit'.
		static ISynthRecorder()
		{
			Il2CppClassPointerStore<ISynthRecorder>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Synthesizer", "ISynthRecorder");
			ISynthRecorder.NativeMethodInfoPtr_StartRecording_Public_Abstract_Virtual_New_Void_AudioClip_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISynthRecorder>.NativeClassPtr, 100665013);
			ISynthRecorder.NativeMethodInfoPtr_StopRecording_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISynthRecorder>.NativeClassPtr, 100665014);
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x00017431 File Offset: 0x00015631
		public ISynthRecorder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CFF RID: 3327
		private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Abstract_Virtual_New_Void_AudioClip_Single_Single_Int32_0;

		// Token: 0x04000D00 RID: 3328
		private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Abstract_Virtual_New_Void_0;
	}
}
