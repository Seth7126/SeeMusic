using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000039 RID: 57
	public sealed class TextProcessingStack<T> : ValueType
	{
		// Token: 0x060004BA RID: 1210 RVA: 0x00015DCC File Offset: 0x00013FCC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 920286, RefRangeEnd = 920302, XrefRangeStart = 920286, XrefRangeEnd = 920302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextProcessingStack(Il2CppArrayBase<T> stack)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00015E34 File Offset: 0x00014034
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 920306, RefRangeEnd = 920311, XrefRangeStart = 920306, XrefRangeEnd = 920311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextProcessingStack(int capacity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00015E98 File Offset: 0x00014098
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 920322, RefRangeEnd = 920330, XrefRangeStart = 920322, XrefRangeEnd = 920330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00015EE0 File Offset: 0x000140E0
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 920334, RefRangeEnd = 920344, XrefRangeStart = 920334, XrefRangeEnd = 920344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDefault(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr_SetDefault_Public_Void_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00015F7C File Offset: 0x0001417C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 920344, RefRangeEnd = 920349, XrefRangeStart = 920344, XrefRangeEnd = 920349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr_Add_Public_Void_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00016018 File Offset: 0x00014218
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 920349, RefRangeEnd = 920352, XrefRangeStart = 920349, XrefRangeEnd = 920352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Remove()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr_Remove_Public_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001606C File Offset: 0x0001426C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1046804, XrefRangeEnd = 1046806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr_Push_Public_Void_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00016108 File Offset: 0x00014308
		[CallerCount(0)]
		public unsafe T Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr_Pop_Public_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001615C File Offset: 0x0001435C
		[CallerCount(0)]
		public unsafe T Peek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr_Peek_Public_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000161B0 File Offset: 0x000143B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 920315, RefRangeEnd = 920316, XrefRangeStart = 920315, XrefRangeEnd = 920316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T CurrentItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextProcessingStack<T>.NativeMethodInfoPtr_CurrentItem_Public_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00016204 File Offset: 0x00014404
		// Note: this type is marked as 'beforefieldinit'.
		static TextProcessingStack()
		{
			Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.TextCoreTextEngineModule.dll", "UnityEngine.TextCore.Text", "TextProcessingStack`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr);
			TextProcessingStack<T>.NativeFieldInfoPtr_itemStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, "itemStack");
			TextProcessingStack<T>.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, "index");
			TextProcessingStack<T>.NativeFieldInfoPtr_m_DefaultItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, "m_DefaultItem");
			TextProcessingStack<T>.NativeFieldInfoPtr_m_Capacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, "m_Capacity");
			TextProcessingStack<T>.NativeFieldInfoPtr_m_RolloverSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, "m_RolloverSize");
			TextProcessingStack<T>.NativeFieldInfoPtr_m_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, "m_Count");
			TextProcessingStack<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663591);
			TextProcessingStack<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663592);
			TextProcessingStack<T>.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663593);
			TextProcessingStack<T>.NativeMethodInfoPtr_SetDefault_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663594);
			TextProcessingStack<T>.NativeMethodInfoPtr_Add_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663595);
			TextProcessingStack<T>.NativeMethodInfoPtr_Remove_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663596);
			TextProcessingStack<T>.NativeMethodInfoPtr_Push_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663597);
			TextProcessingStack<T>.NativeMethodInfoPtr_Pop_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663598);
			TextProcessingStack<T>.NativeMethodInfoPtr_Peek_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663599);
			TextProcessingStack<T>.NativeMethodInfoPtr_CurrentItem_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr, 100663600);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0000248C File Offset: 0x0000068C
		public TextProcessingStack(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000163AF File Offset: 0x000145AF
		public TextProcessingStack()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextProcessingStack<T>>.NativeClassPtr))
		{
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x000163C4 File Offset: 0x000145C4
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x000163ED File Offset: 0x000145ED
		public unsafe Il2CppArrayBase<T> itemStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_itemStack);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_itemStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00016414 File Offset: 0x00014614
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x0001643C File Offset: 0x0001463C
		public unsafe int index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00016460 File Offset: 0x00014660
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0001648C File Offset: 0x0001468C
		public unsafe T m_DefaultItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_m_DefaultItem);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_m_DefaultItem);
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

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00016548 File Offset: 0x00014748
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00016570 File Offset: 0x00014770
		public unsafe int m_Capacity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_m_Capacity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_m_Capacity)) = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00016594 File Offset: 0x00014794
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x000165BC File Offset: 0x000147BC
		public unsafe int m_RolloverSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_m_RolloverSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_m_RolloverSize)) = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x000165E0 File Offset: 0x000147E0
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x00016608 File Offset: 0x00014808
		public unsafe int m_Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_m_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextProcessingStack<T>.NativeFieldInfoPtr_m_Count)) = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00008605 File Offset: 0x00006805
		public int Count
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00008605 File Offset: 0x00006805
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00008605 File Offset: 0x00006805
		public int rolloverSize
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeFieldInfoPtr_itemStack;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultItem;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeFieldInfoPtr_m_Capacity;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeFieldInfoPtr_m_RolloverSize;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeFieldInfoPtr_m_Count;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_SetDefault_Public_Void_T_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_T_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_T_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_T_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Public_T_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_Peek_Public_T_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_CurrentItem_Public_T_0;

		// Token: 0x0400041A RID: 1050
		public const int k_DefaultCapacity = 4;
	}
}
