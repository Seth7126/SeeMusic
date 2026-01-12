using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Data.SqlTypes
{
	// Token: 0x020000BB RID: 187
	[Serializable]
	public class SqlTypeException : SystemException
	{
		// Token: 0x06001116 RID: 4374 RVA: 0x00061084 File Offset: 0x0005F284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710836, XrefRangeEnd = 710839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlTypeException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlTypeException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x000610D0 File Offset: 0x0005F2D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710839, XrefRangeEnd = 710840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlTypeException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlTypeException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00061134 File Offset: 0x0005F334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710840, XrefRangeEnd = 710841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlTypeException(string message, Exception e)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlTypeException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x000611B0 File Offset: 0x0005F3B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 710849, RefRangeEnd = 710851, XrefRangeStart = 710841, XrefRangeEnd = 710849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SqlTypeException(SerializationInfo si, StreamingContext sc)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(si);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlTypeException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x00061230 File Offset: 0x0005F430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 710851, XrefRangeEnd = 710858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SerializationInfo SqlTypeExceptionSerialization(SerializationInfo si, StreamingContext sc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(si);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sc));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SqlTypeException.NativeMethodInfoPtr_SqlTypeExceptionSerialization_Private_Static_SerializationInfo_SerializationInfo_StreamingContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr3) : null;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x000612AC File Offset: 0x0005F4AC
		// Note: this type is marked as 'beforefieldinit'.
		static SqlTypeException()
		{
			Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data.SqlTypes", "SqlTypeException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr);
			SqlTypeException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr, 100665882);
			SqlTypeException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr, 100665883);
			SqlTypeException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr, 100665884);
			SqlTypeException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr, 100665885);
			SqlTypeException.NativeMethodInfoPtr_SqlTypeExceptionSerialization_Private_Static_SerializationInfo_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SqlTypeException>.NativeClassPtr, 100665886);
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0000EA6C File Offset: 0x0000CC6C
		public SqlTypeException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E26 RID: 3622
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000E27 RID: 3623
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000E28 RID: 3624
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;

		// Token: 0x04000E29 RID: 3625
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04000E2A RID: 3626
		private static readonly IntPtr NativeMethodInfoPtr_SqlTypeExceptionSerialization_Private_Static_SerializationInfo_SerializationInfo_StreamingContext_0;
	}
}
