using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace ForieroEngine.MIDIUnified.Synthesizer
{
	// Token: 0x020000EF RID: 239
	public class ISynthProvider : Il2CppObjectBase
	{
		// Token: 0x0600106B RID: 4203 RVA: 0x0004A5C8 File Offset: 0x000487C8
		[CallerCount(0)]
		public unsafe virtual int Start(Synth.Settings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref settings;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISynthProvider.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Int32_Settings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x0004A638 File Offset: 0x00048838
		[CallerCount(0)]
		public unsafe virtual int Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISynthProvider.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0004A694 File Offset: 0x00048894
		[CallerCount(0)]
		public unsafe virtual int SendShortMessage(int Command, int Data1, int Data2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref Command;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Data2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ISynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0004A728 File Offset: 0x00048928
		// Note: this type is marked as 'beforefieldinit'.
		static ISynthProvider()
		{
			Il2CppClassPointerStore<ISynthProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Synthesizer", "ISynthProvider");
			ISynthProvider.NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Int32_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISynthProvider>.NativeClassPtr, 100665010);
			ISynthProvider.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISynthProvider>.NativeClassPtr, 100665011);
			ISynthProvider.NativeMethodInfoPtr_SendShortMessage_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ISynthProvider>.NativeClassPtr, 100665012);
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00017431 File Offset: 0x00015631
		public ISynthProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000CFC RID: 3324
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Abstract_Virtual_New_Int32_Settings_0;

		// Token: 0x04000CFD RID: 3325
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x04000CFE RID: 3326
		private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Abstract_Virtual_New_Int32_Int32_Int32_Int32_0;
	}
}
