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
	// Token: 0x02000030 RID: 48
	public sealed class PropertyReader<TObject, TValue> : Object
	{
		// Token: 0x06000189 RID: 393 RVA: 0x00009350 File Offset: 0x00007550
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144711, XrefRangeEnd = 1144713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TValue GetValue(TObject obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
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
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PropertyReader<TObject, TValue>.NativeMethodInfoPtr_GetValue_Public_TValue_TObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.PointerToValueGeneric<TValue>(intPtr2, false, true);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000093F4 File Offset: 0x000075F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144713, XrefRangeEnd = 1144717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Namotion_Reflection_IPropertyReader_GetValue(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PropertyReader<TObject, TValue>.NativeMethodInfoPtr_Namotion_Reflection_IPropertyReader_GetValue_Private_Virtual_Final_New_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00009464 File Offset: 0x00007664
		// Note: this type is marked as 'beforefieldinit'.
		static PropertyReader()
		{
			Il2CppClassPointerStore<PropertyReader<TObject, TValue>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "PropertyReader`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TObject>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TValue>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PropertyReader<TObject, TValue>>.NativeClassPtr);
			PropertyReader<TObject, TValue>.NativeFieldInfoPtr__propertyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyReader<TObject, TValue>>.NativeClassPtr, "_propertyInfo");
			PropertyReader<TObject, TValue>.NativeFieldInfoPtr__getter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PropertyReader<TObject, TValue>>.NativeClassPtr, "_getter");
			PropertyReader<TObject, TValue>.NativeMethodInfoPtr_GetValue_Public_TValue_TObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyReader<TObject, TValue>>.NativeClassPtr, 100663461);
			PropertyReader<TObject, TValue>.NativeMethodInfoPtr_Namotion_Reflection_IPropertyReader_GetValue_Private_Virtual_Final_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PropertyReader<TObject, TValue>>.NativeClassPtr, 100663462);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002BBC File Offset: 0x00000DBC
		public PropertyReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00009534 File Offset: 0x00007734
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00009568 File Offset: 0x00007768
		public unsafe PropertyInfo _propertyInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyReader<TObject, TValue>.NativeFieldInfoPtr__propertyInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyReader<TObject, TValue>.NativeFieldInfoPtr__propertyInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00009590 File Offset: 0x00007790
		// (set) Token: 0x06000190 RID: 400 RVA: 0x000095C4 File Offset: 0x000077C4
		public unsafe Func<TObject, TValue> _getter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyReader<TObject, TValue>.NativeFieldInfoPtr__getter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TObject, TValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PropertyReader<TObject, TValue>.NativeFieldInfoPtr__getter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeFieldInfoPtr__propertyInfo;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeFieldInfoPtr__getter;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_TValue_TObject_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_Namotion_Reflection_IPropertyReader_GetValue_Private_Virtual_Final_New_Object_Object_0;
	}
}
