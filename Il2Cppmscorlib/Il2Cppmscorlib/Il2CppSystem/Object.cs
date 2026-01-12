using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000215 RID: 533
	[Serializable]
	public class Object : Il2CppObjectBase
	{
		// Token: 0x06001A53 RID: 6739 RVA: 0x0009F8E4 File Offset: 0x0009DAE4
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object.NativeMethodInfoPtr_Equals_Public_Virtual_New_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x0009F958 File Offset: 0x0009DB58
		[CallerCount(212)]
		[CachedScanResults(RefRangeStart = 1284601, RefRangeEnd = 1284813, XrefRangeStart = 1284601, XrefRangeEnd = 1284601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Equals(Object objA, Object objB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object.NativeMethodInfoPtr_Equals_Public_Static_Boolean_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x0009F9C8 File Offset: 0x0009DBC8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Object>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0009FA14 File Offset: 0x0009DC14
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object.NativeMethodInfoPtr_Finalize_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x0009FA64 File Offset: 0x0009DC64
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1284814, RefRangeEnd = 1284832, XrefRangeStart = 1284813, XrefRangeEnd = 1284814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object.NativeMethodInfoPtr_GetHashCode_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x0009FAC0 File Offset: 0x0009DCC0
		[CallerCount(738)]
		[CachedScanResults(RefRangeStart = 1284833, RefRangeEnd = 1285571, XrefRangeStart = 1284832, XrefRangeEnd = 1284833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetIl2CppType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object.NativeMethodInfoPtr_GetIl2CppType_Public_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x0009FB18 File Offset: 0x0009DD18
		[CallerCount(59)]
		[CachedScanResults(RefRangeStart = 1282564, RefRangeEnd = 1282623, XrefRangeStart = 1282564, XrefRangeEnd = 1282623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object MemberwiseClone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object.NativeMethodInfoPtr_MemberwiseClone_Protected_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x0009FB70 File Offset: 0x0009DD70
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1285573, RefRangeEnd = 1285579, XrefRangeStart = 1285571, XrefRangeEnd = 1285573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Object.NativeMethodInfoPtr_ToString_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x0009FBC8 File Offset: 0x0009DDC8
		[CallerCount(1835)]
		[CachedScanResults(RefRangeStart = 506673, RefRangeEnd = 508508, XrefRangeStart = 506673, XrefRangeEnd = 508508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ReferenceEquals(Object objA, Object objB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object.NativeMethodInfoPtr_ReferenceEquals_Public_Static_Boolean_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x0009FC38 File Offset: 0x0009DE38
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1284814, RefRangeEnd = 1284832, XrefRangeStart = 1284814, XrefRangeEnd = 1284832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InternalGetHashCode(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object.NativeMethodInfoPtr_InternalGetHashCode_Internal_Static_Int32_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x0009FC90 File Offset: 0x0009DE90
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FieldGetter(string typeName, string fieldName, ref Object val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(val);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Object.NativeMethodInfoPtr_FieldGetter_Private_Void_String_String_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			val = ((intPtr4 == 0) ? null : new Object(intPtr4));
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x0009FD3C File Offset: 0x0009DF3C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FieldSetter(string typeName, string fieldName, Object val)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(typeName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fieldName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Object.NativeMethodInfoPtr_FieldSetter_Private_Void_String_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x0009FDC8 File Offset: 0x0009DFC8
		// Note: this type is marked as 'beforefieldinit'.
		static Object()
		{
			Il2CppClassPointerStore<Object>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Object");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Object>.NativeClassPtr);
			Object.NativeMethodInfoPtr_Equals_Public_Virtual_New_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667399);
			Object.NativeMethodInfoPtr_Equals_Public_Static_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667400);
			Object.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667401);
			Object.NativeMethodInfoPtr_Finalize_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667402);
			Object.NativeMethodInfoPtr_GetHashCode_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667403);
			Object.NativeMethodInfoPtr_GetIl2CppType_Public_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667404);
			Object.NativeMethodInfoPtr_MemberwiseClone_Protected_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667405);
			Object.NativeMethodInfoPtr_ToString_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667406);
			Object.NativeMethodInfoPtr_ReferenceEquals_Public_Static_Boolean_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667407);
			Object.NativeMethodInfoPtr_InternalGetHashCode_Internal_Static_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667408);
			Object.NativeMethodInfoPtr_FieldGetter_Private_Void_String_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667409);
			Object.NativeMethodInfoPtr_FieldSetter_Private_Void_String_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Object>.NativeClassPtr, 100667410);
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x000068BA File Offset: 0x00004ABA
		public Object(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x0009FEE8 File Offset: 0x0009E0E8
		public static implicit operator Object(string A_0)
		{
			return A_0;
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x0009FEF0 File Offset: 0x0009E0F0
		public static implicit operator Object(sbyte value)
		{
			SByte @sbyte = default(SByte);
			@sbyte.m_value = value;
			return @sbyte.BoxIl2CppObject();
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x0009FF18 File Offset: 0x0009E118
		public static implicit operator Object(byte value)
		{
			Byte @byte = default(Byte);
			@byte.m_value = value;
			return @byte.BoxIl2CppObject();
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x0009FF40 File Offset: 0x0009E140
		public static implicit operator Object(short value)
		{
			Int16 @int = default(Int16);
			@int.m_value = value;
			return @int.BoxIl2CppObject();
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x0009FF68 File Offset: 0x0009E168
		public static implicit operator Object(ushort value)
		{
			UInt16 @uint = default(UInt16);
			@uint.m_value = value;
			return @uint.BoxIl2CppObject();
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x0009FF90 File Offset: 0x0009E190
		public static implicit operator Object(int value)
		{
			Int32 @int = default(Int32);
			@int.m_value = value;
			return @int.BoxIl2CppObject();
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x0009FFB8 File Offset: 0x0009E1B8
		public static implicit operator Object(uint value)
		{
			UInt32 @uint = default(UInt32);
			@uint.m_value = value;
			return @uint.BoxIl2CppObject();
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x0009FFE0 File Offset: 0x0009E1E0
		public static implicit operator Object(long value)
		{
			Int64 @int = default(Int64);
			@int.m_value = value;
			return @int.BoxIl2CppObject();
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x000A0008 File Offset: 0x0009E208
		public static implicit operator Object(ulong value)
		{
			UInt64 @uint = default(UInt64);
			@uint.m_value = value;
			return @uint.BoxIl2CppObject();
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x000A0030 File Offset: 0x0009E230
		public static implicit operator Object(float value)
		{
			Single single = default(Single);
			single.m_value = value;
			return single.BoxIl2CppObject();
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x000A0058 File Offset: 0x0009E258
		public static implicit operator Object(double value)
		{
			Double @double = default(Double);
			@double.m_value = value;
			return @double.BoxIl2CppObject();
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x000A0080 File Offset: 0x0009E280
		public static implicit operator Object(char value)
		{
			Char @char = default(Char);
			@char.m_value = value;
			return @char.BoxIl2CppObject();
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x000A00A8 File Offset: 0x0009E2A8
		public static implicit operator Object(bool value)
		{
			Boolean boolean = default(Boolean);
			boolean.m_value = value;
			return boolean.BoxIl2CppObject();
		}

		// Token: 0x04001848 RID: 6216
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_New_Boolean_Object_0;

		// Token: 0x04001849 RID: 6217
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Static_Boolean_Object_Object_0;

		// Token: 0x0400184A RID: 6218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400184B RID: 6219
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_New_Void_0;

		// Token: 0x0400184C RID: 6220
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_New_Int32_0;

		// Token: 0x0400184D RID: 6221
		private static readonly IntPtr NativeMethodInfoPtr_GetIl2CppType_Public_Type_0;

		// Token: 0x0400184E RID: 6222
		private static readonly IntPtr NativeMethodInfoPtr_MemberwiseClone_Protected_Object_0;

		// Token: 0x0400184F RID: 6223
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_New_String_0;

		// Token: 0x04001850 RID: 6224
		private static readonly IntPtr NativeMethodInfoPtr_ReferenceEquals_Public_Static_Boolean_Object_Object_0;

		// Token: 0x04001851 RID: 6225
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetHashCode_Internal_Static_Int32_Object_0;

		// Token: 0x04001852 RID: 6226
		private static readonly IntPtr NativeMethodInfoPtr_FieldGetter_Private_Void_String_String_byref_Object_0;

		// Token: 0x04001853 RID: 6227
		private static readonly IntPtr NativeMethodInfoPtr_FieldSetter_Private_Void_String_String_Object_0;
	}
}
