using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.IO
{
	// Token: 0x0200077D RID: 1917
	[Serializable]
	public class DriveNotFoundException : IOException
	{
		// Token: 0x06005EA9 RID: 24233 RVA: 0x00203544 File Offset: 0x00201744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369226, XrefRangeEnd = 1369229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DriveNotFoundException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DriveNotFoundException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DriveNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EAA RID: 24234 RVA: 0x00203590 File Offset: 0x00201790
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1366396, RefRangeEnd = 1366400, XrefRangeStart = 1366396, XrefRangeEnd = 1366400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DriveNotFoundException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DriveNotFoundException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DriveNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005EAB RID: 24235 RVA: 0x002035F4 File Offset: 0x002017F4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DriveNotFoundException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DriveNotFoundException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DriveNotFoundException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EAC RID: 24236 RVA: 0x00203674 File Offset: 0x00201874
		// Note: this type is marked as 'beforefieldinit'.
		static DriveNotFoundException()
		{
			Il2CppClassPointerStore<DriveNotFoundException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "DriveNotFoundException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DriveNotFoundException>.NativeClassPtr);
			DriveNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DriveNotFoundException>.NativeClassPtr, 100675996);
			DriveNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DriveNotFoundException>.NativeClassPtr, 100675997);
			DriveNotFoundException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DriveNotFoundException>.NativeClassPtr, 100675998);
		}

		// Token: 0x06005EAD RID: 24237 RVA: 0x001F6240 File Offset: 0x001F4440
		public DriveNotFoundException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004ED6 RID: 20182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004ED7 RID: 20183
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004ED8 RID: 20184
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
