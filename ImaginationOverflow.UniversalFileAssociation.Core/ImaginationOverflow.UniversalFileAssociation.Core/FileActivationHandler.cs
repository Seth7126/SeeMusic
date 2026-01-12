using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using ImaginationOverflow.UniversalFileAssociation.Data;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000007 RID: 7
	public sealed class FileActivationHandler : MulticastDelegate
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002C3C File Offset: 0x00000E3C
		[CallerCount(292)]
		[CachedScanResults(RefRangeStart = 52781, RefRangeEnd = 53073, XrefRangeStart = 52781, XrefRangeEnd = 53073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileActivationHandler(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileActivationHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileActivationHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002CB4 File Offset: 0x00000EB4
		[CallerCount(0)]
		public unsafe void Invoke(FileInformation s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileActivationHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002D10 File Offset: 0x00000F10
		// Note: this type is marked as 'beforefieldinit'.
		static FileActivationHandler()
		{
			Il2CppClassPointerStore<FileActivationHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Core.dll", "ImaginationOverflow.UniversalFileAssociation", "FileActivationHandler");
			FileActivationHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileActivationHandler>.NativeClassPtr, 100663316);
			FileActivationHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileActivationHandler>.NativeClassPtr, 100663317);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002D5E File Offset: 0x00000F5E
		public FileActivationHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002D67 File Offset: 0x00000F67
		public static implicit operator FileActivationHandler(Action<FileInformation> A_0)
		{
			return DelegateSupport.ConvertDelegate<FileActivationHandler>(A_0);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002D6F File Offset: 0x00000F6F
		public static FileActivationHandler operator +(FileActivationHandler A_0, FileActivationHandler A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<FileActivationHandler>();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002D7D File Offset: 0x00000F7D
		public static FileActivationHandler operator -(FileActivationHandler A_0, FileActivationHandler A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<FileActivationHandler>();
			}
			return delegate2;
		}

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_FileInformation_0;
	}
}
