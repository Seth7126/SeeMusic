using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using ImaginationOverflow.UniversalFileAssociation.Data;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000008 RID: 8
	public class IFileProvider : Il2CppObjectBase
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002D90 File Offset: 0x00000F90
		[CallerCount(0)]
		public unsafe virtual bool Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFileProvider.NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002DEC File Offset: 0x00000FEC
		[CallerCount(0)]
		public unsafe virtual void add_FileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFileProvider.NativeMethodInfoPtr_add_FileReceived_Public_Abstract_Virtual_New_add_Void_Action_1_FileInformation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002E50 File Offset: 0x00001050
		[CallerCount(0)]
		public unsafe virtual void remove_FileReceived(Action<FileInformation> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFileProvider.NativeMethodInfoPtr_remove_FileReceived_Public_Abstract_Virtual_New_rem_Void_Action_1_FileInformation_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002EB4 File Offset: 0x000010B4
		[CallerCount(0)]
		public unsafe virtual void PollInfoAfterPause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IFileProvider.NativeMethodInfoPtr_PollInfoAfterPause_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002F04 File Offset: 0x00001104
		// Note: this type is marked as 'beforefieldinit'.
		static IFileProvider()
		{
			Il2CppClassPointerStore<IFileProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Core.dll", "ImaginationOverflow.UniversalFileAssociation", "IFileProvider");
			IFileProvider.NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFileProvider>.NativeClassPtr, 100663318);
			IFileProvider.NativeMethodInfoPtr_add_FileReceived_Public_Abstract_Virtual_New_add_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFileProvider>.NativeClassPtr, 100663319);
			IFileProvider.NativeMethodInfoPtr_remove_FileReceived_Public_Abstract_Virtual_New_rem_Void_Action_1_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFileProvider>.NativeClassPtr, 100663320);
			IFileProvider.NativeMethodInfoPtr_PollInfoAfterPause_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IFileProvider>.NativeClassPtr, 100663321);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002F7A File Offset: 0x0000117A
		public IFileProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_add_FileReceived_Public_Abstract_Virtual_New_add_Void_Action_1_FileInformation_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_remove_FileReceived_Public_Abstract_Virtual_New_rem_Void_Action_1_FileInformation_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_PollInfoAfterPause_Public_Abstract_Virtual_New_Void_0;
	}
}
