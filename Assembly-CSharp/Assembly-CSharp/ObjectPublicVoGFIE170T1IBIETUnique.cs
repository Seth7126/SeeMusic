using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

// Token: 0x0200000B RID: 11
[ObfuscatedName("AKPFEOMFKAH")]
public class ObjectPublicVoGFIE170T1IBIETUnique : Object
{
	// Token: 0x0600023C RID: 572 RVA: 0x0000B89C File Offset: 0x00009A9C
	[CallerCount(2066)]
	[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ObjectPublicVoGFIE170T1IBIETUnique()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000B8E8 File Offset: 0x00009AE8
	[CallerCount(19)]
	[CachedScanResults(RefRangeStart = 19775, RefRangeEnd = 19794, XrefRangeStart = 19773, XrefRangeEnd = 19775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static IEnumerable<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>> Method_Public_Static_IEnumerable_1_ValueTypeNPublicSealedTGHHITUnique_1_T_IEnumerable_1_T_0<T>(IEnumerable<T> param_0)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_0);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.MethodInfoStoreGeneric_Method_Public_Static_IEnumerable_1_ValueTypeNPublicSealedTGHHITUnique_1_T_IEnumerable_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>>(intPtr3) : null;
		}
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000B948 File Offset: 0x00009B48
	// Note: this type is marked as 'beforefieldinit'.
	static ObjectPublicVoGFIE170T1IBIETUnique()
	{
		Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "AKPFEOMFKAH");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique>.NativeClassPtr);
		ObjectPublicVoGFIE170T1IBIETUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique>.NativeClassPtr, 100663496);
		ObjectPublicVoGFIE170T1IBIETUnique.NativeMethodInfoPtr_Method_Public_Static_IEnumerable_1_ValueTypeNPublicSealedTGHHITUnique_1_T_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique>.NativeClassPtr, 100663497);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00003C40 File Offset: 0x00001E40
	public ObjectPublicVoGFIE170T1IBIETUnique(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400017E RID: 382
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0400017F RID: 383
	private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_IEnumerable_1_ValueTypeNPublicSealedTGHHITUnique_1_T_IEnumerable_1_T_0;

	// Token: 0x0200000C RID: 12
	[ObfuscatedName("AKPFEOMFKAH/GFHEFCCHIAO")]
	public sealed class ValueTypeNPublicSealedTGHHITUnique<T> : ValueType
	{
		// Token: 0x06000240 RID: 576 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		[CallerCount(141)]
		[CachedScanResults(RefRangeStart = 4319, RefRangeEnd = 4460, XrefRangeStart = 4317, XrefRangeEnd = 4319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTypeNPublicSealedTGHHITUnique(T param_1, T param_2)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = param_1;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref param_1;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				T t2 = param_2;
				intPtr2 = ((t2 is string) ? IL2CPP.ManagedStringToIl2Cpp(t2 as string) : IL2CPP.Il2CppObjectBaseToPtr(t2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref param_2;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>.NativeMethodInfoPtr__ctor_Public_Void_T_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000BA9C File Offset: 0x00009C9C
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTypeNPublicSealedTGHHITUnique()
		{
			Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique>.NativeClassPtr, "GFHEFCCHIAO"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr);
			ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>.NativeFieldInfoPtr_field_Public_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr, "GHGLLGBPCHO");
			ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>.NativeFieldInfoPtr_field_Public_T_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr, "HIFILDPODLK");
			ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>.NativeMethodInfoPtr__ctor_Public_Void_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr, 100663498);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000BB3E File Offset: 0x00009D3E
		public ValueTypeNPublicSealedTGHHITUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000BB47 File Offset: 0x00009D47
		public ValueTypeNPublicSealedTGHHITUnique()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr))
		{
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000BB5C File Offset: 0x00009D5C
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000BB88 File Offset: 0x00009D88
		public unsafe T field_Public_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>.NativeFieldInfoPtr_field_Public_T_0);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>.NativeFieldInfoPtr_field_Public_T_0);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000BC44 File Offset: 0x00009E44
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000BC70 File Offset: 0x00009E70
		public unsafe T field_Public_T_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>.NativeFieldInfoPtr_field_Public_T_1);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>.NativeFieldInfoPtr_field_Public_T_1);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_T_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_T_1;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_T_T_0;
	}

	// Token: 0x0200000D RID: 13
	[ObfuscatedName("AKPFEOMFKAH/OEKDIALNNMM")]
	public class ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T> : Object
	{
		// Token: 0x06000248 RID: 584 RVA: 0x0000BD2C File Offset: 0x00009F2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 19571, XrefRangeEnd = 19573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000BD84 File Offset: 0x00009F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_1, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000BDDC File Offset: 0x00009FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_2, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000BE34 File Offset: 0x0000A034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_3()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_3, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000BE8C File Offset: 0x0000A08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_4, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000BEE4 File Offset: 0x0000A0E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_5()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_5, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000BF3C File Offset: 0x0000A13C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_6()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_6, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000BF94 File Offset: 0x0000A194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_7, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000BFEC File Offset: 0x0000A1EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_8()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_8, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000C044 File Offset: 0x0000A244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_9, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000C09C File Offset: 0x0000A29C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_10()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_10, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000C0F4 File Offset: 0x0000A2F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_11, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000C14C File Offset: 0x0000A34C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_12()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_12, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000C1A4 File Offset: 0x0000A3A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_13, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000C1FC File Offset: 0x0000A3FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_14()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_14, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000C254 File Offset: 0x0000A454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_15()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_15, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000C2AC File Offset: 0x0000A4AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_16()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_16, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000C304 File Offset: 0x0000A504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_17()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_17, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C35C File Offset: 0x0000A55C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_18()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_18, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000C3B4 File Offset: 0x0000A5B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_19()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_19, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000C40C File Offset: 0x0000A60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_20()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_20, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C464 File Offset: 0x0000A664
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_21()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_21, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C4BC File Offset: 0x0000A6BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_22()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_22, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C514 File Offset: 0x0000A714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_23()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_23, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000C56C File Offset: 0x0000A76C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 19573, XrefRangeEnd = 19576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_ValueTypeNPublicSealedTGHHITUnique_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>>(intPtr3) : null;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_24()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_24, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000C61C File Offset: 0x0000A81C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_25()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_25, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000C674 File Offset: 0x0000A874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_26()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_26, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000C6CC File Offset: 0x0000A8CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_27()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_27, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000C724 File Offset: 0x0000A924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_28()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_28, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000C77C File Offset: 0x0000A97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_29()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_29, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_30()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_30, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000C82C File Offset: 0x0000AA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_31()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_31, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000C884 File Offset: 0x0000AA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_32, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000C8DC File Offset: 0x0000AADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_33()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_33, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000C934 File Offset: 0x0000AB34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_34()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_34, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000C98C File Offset: 0x0000AB8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_35()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_35, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000C9E4 File Offset: 0x0000ABE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_36()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_36, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000CA3C File Offset: 0x0000AC3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_37()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_37, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000CA94 File Offset: 0x0000AC94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_38()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_38, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_39()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_39, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000CB44 File Offset: 0x0000AD44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_40()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_40, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000CB9C File Offset: 0x0000AD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_41()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_41, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19576, XrefRangeEnd = 19579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique(IEnumerable<T> param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(param_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000CC58 File Offset: 0x0000AE58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_42()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_42, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_45, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000CD08 File Offset: 0x0000AF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_43()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_43, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000CD60 File Offset: 0x0000AF60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator Method_Private_Virtual_Final_New_IEnumerator_44()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_44, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000CDB8 File Offset: 0x0000AFB8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique()
		{
			Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique>.NativeClassPtr, "OEKDIALNNMM"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeFieldInfoPtr_field_Public_IEnumerable_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, "AAICOEEJBHA");
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663499);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_1 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663500);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_2 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663501);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_3 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663502);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_4 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663503);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_5 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663504);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_6 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663505);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_7 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663506);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_8 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663507);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_9 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663508);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_10 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663509);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_11 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663510);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_12 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663511);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_13 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663512);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_14 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663513);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_15 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663514);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_16 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663515);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_17 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663516);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_18 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663517);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_19 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663518);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_20 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663519);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_21 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663520);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_22 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663521);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_23 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663522);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_ValueTypeNPublicSealedTGHHITUnique_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663523);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_24 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663524);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_25 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663525);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_26 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663526);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_27 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663527);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_28 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663528);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_29 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663529);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_30 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663530);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_31 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663531);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_32 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663532);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_33 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663533);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_34 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663534);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_35 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663535);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_36 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663536);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_37 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663537);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_38 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663538);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_39 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663539);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_40 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663540);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_41 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663541);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663542);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_42 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663543);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_45 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663544);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_43 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663545);
			ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_44 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, 100663546);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00003C40 File Offset: 0x00001E40
		public ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000D228 File Offset: 0x0000B428
		public unsafe IEnumerable<T> field_Public_IEnumerable_1_T_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeFieldInfoPtr_field_Public_IEnumerable_1_T_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.NativeFieldInfoPtr_field_Public_IEnumerable_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_IEnumerable_1_T_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_1;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_2;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_3;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_4;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_5;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_6;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_7;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_8;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_9;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_10;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_11;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_12;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_13;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_14;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_15;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_16;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_17;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_18;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_19;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_20;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_21;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_22;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_23;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_ValueTypeNPublicSealedTGHHITUnique_1_T_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_24;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_25;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_26;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_27;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_28;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_29;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_30;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_31;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_32;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_33;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_34;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_35;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_36;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_37;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_38;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_39;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_40;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_41;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_42;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_45;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_43;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_44;

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("AKPFEOMFKAH/OEKDIALNNMM/OLMNAJBCOJN")]
		public sealed class ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique : Object
		{
			// Token: 0x0600027C RID: 636 RVA: 0x0000D250 File Offset: 0x0000B450
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4460, XrefRangeEnd = 4461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600027D RID: 637 RVA: 0x0000D2B0 File Offset: 0x0000B4B0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600027E RID: 638 RVA: 0x0000D2F4 File Offset: 0x0000B4F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 19542, XrefRangeEnd = 19563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x0600027F RID: 639 RVA: 0x0000D344 File Offset: 0x0000B544
			public unsafe ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T> System.Collections.Generic.IEnumerator<CjLib.CollectionUtil.Pair<T>>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_CjLib_CollectionUtil_Pair_T___get_Current_Private_Virtual_Final_New_get_ValueTypeNPublicSealedTGHHITUnique_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>(intPtr);
				}
			}

			// Token: 0x06000280 RID: 640 RVA: 0x0000D390 File Offset: 0x0000B590
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 19563, XrefRangeEnd = 19569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x06000281 RID: 641 RVA: 0x0000D3D4 File Offset: 0x0000B5D4
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 19569, XrefRangeEnd = 19571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000282 RID: 642 RVA: 0x0000D42C File Offset: 0x0000B62C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique()
			{
				Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>.NativeClassPtr, "OLMNAJBCOJN"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr);
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, "<>1__state");
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Private_ValueTypeNPublicSealedTGHHITUnique_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, "<>2__current");
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, "<>4__this");
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr__itPrev_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, "<itPrev>5__2");
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr__itCurr_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, "<itCurr>5__3");
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, 100663547);
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, 100663548);
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, 100663549);
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_CjLib_CollectionUtil_Pair_T___get_Current_Private_Virtual_Final_New_get_ValueTypeNPublicSealedTGHHITUnique_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, 100663550);
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, 100663551);
				ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique>.NativeClassPtr, 100663552);
			}

			// Token: 0x06000283 RID: 643 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x06000284 RID: 644 RVA: 0x0000D570 File Offset: 0x0000B770
			// (set) Token: 0x06000285 RID: 645 RVA: 0x0000D598 File Offset: 0x0000B798
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x06000286 RID: 646 RVA: 0x0000D5BC File Offset: 0x0000B7BC
			// (set) Token: 0x06000287 RID: 647 RVA: 0x0000D5EE File Offset: 0x0000B7EE
			public ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T> field_Private_ValueTypeNPublicSealedTGHHITUnique_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Private_ValueTypeNPublicSealedTGHHITUnique_1_T_0);
					return new ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Private_ValueTypeNPublicSealedTGHHITUnique_1_T_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique.ValueTypeNPublicSealedTGHHITUnique<T>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x06000288 RID: 648 RVA: 0x0000D624 File Offset: 0x0000B824
			// (set) Token: 0x06000289 RID: 649 RVA: 0x0000D658 File Offset: 0x0000B858
			public unsafe ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T> field_Public_ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr_field_Public_ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x0600028A RID: 650 RVA: 0x0000D680 File Offset: 0x0000B880
			// (set) Token: 0x0600028B RID: 651 RVA: 0x0000D6B4 File Offset: 0x0000B8B4
			public unsafe IEnumerator<T> _itPrev_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr__itPrev_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr__itPrev_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x0600028C RID: 652 RVA: 0x0000D6DC File Offset: 0x0000B8DC
			// (set) Token: 0x0600028D RID: 653 RVA: 0x0000D710 File Offset: 0x0000B910
			public unsafe IEnumerator<T> _itCurr_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr__itCurr_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectPublicVoGFIE170T1IBIETUnique.ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique<T>.ObjectNPrivateSealedIEnumerator1GFHEFCCHIAO1TIEnumeratorIDisposableInGF1TOEIE1TObIEUnique.NativeFieldInfoPtr__itCurr_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001B4 RID: 436
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040001B5 RID: 437
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ValueTypeNPublicSealedTGHHITUnique_1_T_0;

			// Token: 0x040001B6 RID: 438
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectNPrivateIEnumerable1GFHEFCCHIAO1TIEnumerableIE1TAAUnique_1_T_0;

			// Token: 0x040001B7 RID: 439
			private static readonly IntPtr NativeFieldInfoPtr__itPrev_5__2;

			// Token: 0x040001B8 RID: 440
			private static readonly IntPtr NativeFieldInfoPtr__itCurr_5__3;

			// Token: 0x040001B9 RID: 441
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040001BA RID: 442
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001BB RID: 443
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040001BC RID: 444
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_CjLib_CollectionUtil_Pair_T___get_Current_Private_Virtual_Final_New_get_ValueTypeNPublicSealedTGHHITUnique_1_T_0;

			// Token: 0x040001BD RID: 445
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001BE RID: 446
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}

	// Token: 0x0200000F RID: 15
	private sealed class MethodInfoStoreGeneric_Method_Public_Static_IEnumerable_1_ValueTypeNPublicSealedTGHHITUnique_1_T_IEnumerable_1_T_0<T>
	{
		// Token: 0x040001BF RID: 447
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObjectPublicVoGFIE170T1IBIETUnique.NativeMethodInfoPtr_Method_Public_Static_IEnumerable_1_ValueTypeNPublicSealedTGHHITUnique_1_T_IEnumerable_1_T_0, Il2CppClassPointerStore<ObjectPublicVoGFIE170T1IBIETUnique>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}
}
