using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x02000153 RID: 339
	[Serializable]
	public class SystemException : Exception
	{
		// Token: 0x06001121 RID: 4385 RVA: 0x000677CC File Offset: 0x000659CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1244726, RefRangeEnd = 1244731, XrefRangeStart = 1244720, XrefRangeEnd = 1244726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00067818 File Offset: 0x00065A18
		[CallerCount(227)]
		[CachedScanResults(RefRangeStart = 1244735, RefRangeEnd = 1244962, XrefRangeStart = 1244731, XrefRangeEnd = 1244735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0006787C File Offset: 0x00065A7C
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 1244966, RefRangeEnd = 1245008, XrefRangeStart = 1244962, XrefRangeEnd = 1244966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemException(string message, Exception innerException)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x000678F8 File Offset: 0x00065AF8
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1241161, RefRangeEnd = 1241226, XrefRangeStart = 1241161, XrefRangeEnd = 1241226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SystemException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SystemException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SystemException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x00067978 File Offset: 0x00065B78
		// Note: this type is marked as 'beforefieldinit'.
		static SystemException()
		{
			Il2CppClassPointerStore<SystemException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "SystemException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemException>.NativeClassPtr);
			SystemException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemException>.NativeClassPtr, 100665954);
			SystemException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemException>.NativeClassPtr, 100665955);
			SystemException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemException>.NativeClassPtr, 100665956);
			SystemException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SystemException>.NativeClassPtr, 100665957);
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0003029C File Offset: 0x0002E49C
		public SystemException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F96 RID: 3990
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000F97 RID: 3991
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000F98 RID: 3992
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;

		// Token: 0x04000F99 RID: 3993
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
