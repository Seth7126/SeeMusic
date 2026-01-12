using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x0200000A RID: 10
	public class ContextualAccessorInfo : ContextualMemberInfo
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000313C File Offset: 0x0000133C
		public unsafe virtual ContextualType AccessorType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualAccessorInfo.NativeMethodInfoPtr_get_AccessorType_Public_Abstract_Virtual_New_get_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000031A0 File Offset: 0x000013A0
		public unsafe Il2CppReferenceArray<Attribute> ContextAttributes
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1143388, RefRangeEnd = 1143395, XrefRangeStart = 1143388, XrefRangeEnd = 1143388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualAccessorInfo.NativeMethodInfoPtr_get_ContextAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000031F8 File Offset: 0x000013F8
		[CallerCount(0)]
		public unsafe virtual Object GetValue(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualAccessorInfo.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003270 File Offset: 0x00001470
		[CallerCount(0)]
		public unsafe virtual void SetValue(Object obj, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualAccessorInfo.NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000032EC File Offset: 0x000014EC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1143396, RefRangeEnd = 1143406, XrefRangeStart = 1143395, XrefRangeEnd = 1143396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetContextAttribute<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualAccessorInfo.MethodInfoStoreGeneric_GetContextAttribute_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000333C File Offset: 0x0000153C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1143396, RefRangeEnd = 1143406, XrefRangeStart = 1143396, XrefRangeEnd = 1143406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<T> GetContextAttributes<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualAccessorInfo.MethodInfoStoreGeneric_GetContextAttributes_Public_IEnumerable_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003394 File Offset: 0x00001594
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextualAccessorInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualAccessorInfo.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000033E0 File Offset: 0x000015E0
		// Note: this type is marked as 'beforefieldinit'.
		static ContextualAccessorInfo()
		{
			Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "ContextualAccessorInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr);
			ContextualAccessorInfo.NativeMethodInfoPtr_get_AccessorType_Public_Abstract_Virtual_New_get_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr, 100663321);
			ContextualAccessorInfo.NativeMethodInfoPtr_get_ContextAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr, 100663322);
			ContextualAccessorInfo.NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr, 100663323);
			ContextualAccessorInfo.NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr, 100663324);
			ContextualAccessorInfo.NativeMethodInfoPtr_GetContextAttribute_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr, 100663325);
			ContextualAccessorInfo.NativeMethodInfoPtr_GetContextAttributes_Public_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr, 100663326);
			ContextualAccessorInfo.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr, 100663327);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000349C File Offset: 0x0000169C
		public ContextualAccessorInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_get_AccessorType_Public_Abstract_Virtual_New_get_ContextualType_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Abstract_Virtual_New_Object_Object_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Abstract_Virtual_New_Void_Object_Object_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_GetContextAttribute_Public_T_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_GetContextAttributes_Public_IEnumerable_1_T_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200000B RID: 11
		private sealed class MethodInfoStoreGeneric_GetContextAttribute_Public_T_0<T>
		{
			// Token: 0x0400002E RID: 46
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ContextualAccessorInfo.NativeMethodInfoPtr_GetContextAttribute_Public_T_0, Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200000C RID: 12
		private sealed class MethodInfoStoreGeneric_GetContextAttributes_Public_IEnumerable_1_T_0<T>
		{
			// Token: 0x0400002F RID: 47
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ContextualAccessorInfo.NativeMethodInfoPtr_GetContextAttributes_Public_IEnumerable_1_T_0, Il2CppClassPointerStore<ContextualAccessorInfo>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
