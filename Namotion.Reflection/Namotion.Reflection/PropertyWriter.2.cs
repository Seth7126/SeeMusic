using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x02000032 RID: 50
	public sealed class PropertyWriter<TObject, TValue> : Object
	{
		// Token: 0x06000196 RID: 406 RVA: 0x00009714 File Offset: 0x00007914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144737, XrefRangeEnd = 1144739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue(TObject obj, TValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TObject).IsValueType)
				{
					TObject tobject = obj;
					intPtr = ((tobject is string) ? IL2CPP.ManagedStringToIl2Cpp(tobject as string) : IL2CPP.Il2CppObjectBaseToPtr(tobject as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(TValue).IsValueType)
			{
				TValue tvalue = value;
				intPtr2 = ((tvalue is string) ? IL2CPP.ManagedStringToIl2Cpp(tvalue as string) : IL2CPP.Il2CppObjectBaseToPtr(tvalue as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref value;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(PropertyWriter<TObject, TValue>.NativeMethodInfoPtr_SetValue_Public_Void_TObject_TValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00009804 File Offset: 0x00007A04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144739, XrefRangeEnd = 1144746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Namotion_Reflection_IPropertyWriter_SetValue(Object obj, Object value)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyWriter<TObject, TValue>.NativeMethodInfoPtr_Namotion_Reflection_IPropertyWriter_SetValue_Private_Virtual_Final_New_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00009878 File Offset: 0x00007A78
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyWriter()
		{
			Il2CppClassPointerStore<PropertyWriter<TObject, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "PropertyWriter`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TObject>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyWriter<TObject, TValue>>.NativeClassPtr);
			PropertyWriter<TObject, TValue>.NativeFieldInfoPtr__propertyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyWriter<TObject, TValue>>.NativeClassPtr, "_propertyInfo");
			PropertyWriter<TObject, TValue>.NativeFieldInfoPtr__setter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyWriter<TObject, TValue>>.NativeClassPtr, "_setter");
			PropertyWriter<TObject, TValue>.NativeMethodInfoPtr_SetValue_Public_Void_TObject_TValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyWriter<TObject, TValue>>.NativeClassPtr, 100663465);
			PropertyWriter<TObject, TValue>.NativeMethodInfoPtr_Namotion_Reflection_IPropertyWriter_SetValue_Private_Virtual_Final_New_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyWriter<TObject, TValue>>.NativeClassPtr, 100663466);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002BBC File Offset: 0x00000DBC
		public PropertyWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00009948 File Offset: 0x00007B48
		// (set) Token: 0x0600019B RID: 411 RVA: 0x0000997C File Offset: 0x00007B7C
		public unsafe PropertyInfo _propertyInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyWriter<TObject, TValue>.NativeFieldInfoPtr__propertyInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyWriter<TObject, TValue>.NativeFieldInfoPtr__propertyInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600019C RID: 412 RVA: 0x000099A4 File Offset: 0x00007BA4
		// (set) Token: 0x0600019D RID: 413 RVA: 0x000099D8 File Offset: 0x00007BD8
		public unsafe Action<TObject, TValue> _setter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyWriter<TObject, TValue>.NativeFieldInfoPtr__setter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TObject, TValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyWriter<TObject, TValue>.NativeFieldInfoPtr__setter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeFieldInfoPtr__propertyInfo;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeFieldInfoPtr__setter;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Public_Void_TObject_TValue_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_Namotion_Reflection_IPropertyWriter_SetValue_Private_Virtual_Final_New_Void_Object_Object_0;
	}
}
