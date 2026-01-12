using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x020001FF RID: 511
	[Serializable]
	public class DelegateSerializationHolder : Object
	{
		// Token: 0x060019B7 RID: 6583 RVA: 0x0009C874 File Offset: 0x0009AA74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283742, XrefRangeEnd = 1283771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DelegateSerializationHolder(SerializationInfo info, StreamingContext ctx)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateSerializationHolder.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x0009C8F4 File Offset: 0x0009AAF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283771, XrefRangeEnd = 1283799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDelegateData(Delegate instance, SerializationInfo info, StreamingContext ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateSerializationHolder.NativeMethodInfoPtr_GetDelegateData_Public_Static_Void_Delegate_SerializationInfo_StreamingContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x0009C974 File Offset: 0x0009AB74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283799, XrefRangeEnd = 1283805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateSerializationHolder.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x0009C9EC File Offset: 0x0009ABEC
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetRealObject(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateSerializationHolder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x0009CA60 File Offset: 0x0009AC60
		// Note: this type is marked as 'beforefieldinit'.
		static DelegateSerializationHolder()
		{
			Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "DelegateSerializationHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr);
			DelegateSerializationHolder.NativeFieldInfoPtr__delegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr, "_delegate");
			DelegateSerializationHolder.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr, 100667320);
			DelegateSerializationHolder.NativeMethodInfoPtr_GetDelegateData_Public_Static_Void_Delegate_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr, 100667321);
			DelegateSerializationHolder.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr, 100667322);
			DelegateSerializationHolder.NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr, 100667323);
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x0000215C File Offset: 0x0000035C
		public DelegateSerializationHolder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x0009CAF4 File Offset: 0x0009ACF4
		// (set) Token: 0x060019BE RID: 6590 RVA: 0x0009CB28 File Offset: 0x0009AD28
		public unsafe Delegate _delegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.NativeFieldInfoPtr__delegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.NativeFieldInfoPtr__delegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040017D8 RID: 6104
		private static readonly IntPtr NativeFieldInfoPtr__delegate;

		// Token: 0x040017D9 RID: 6105
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040017DA RID: 6106
		private static readonly IntPtr NativeMethodInfoPtr_GetDelegateData_Public_Static_Void_Delegate_SerializationInfo_StreamingContext_0;

		// Token: 0x040017DB RID: 6107
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040017DC RID: 6108
		private static readonly IntPtr NativeMethodInfoPtr_GetRealObject_Public_Virtual_Final_New_Object_StreamingContext_0;

		// Token: 0x02000200 RID: 512
		[Serializable]
		public class DelegateEntry : Object
		{
			// Token: 0x060019BF RID: 6591 RVA: 0x0009CB50 File Offset: 0x0009AD50
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1283705, RefRangeEnd = 1283708, XrefRangeStart = 1283696, XrefRangeEnd = 1283705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DelegateEntry(Delegate del, string targetLabel)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(del);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(targetLabel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateSerializationHolder.DelegateEntry.NativeMethodInfoPtr__ctor_Public_Void_Delegate_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060019C0 RID: 6592 RVA: 0x0009CBCC File Offset: 0x0009ADCC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1283740, RefRangeEnd = 1283742, XrefRangeStart = 1283708, XrefRangeEnd = 1283740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Delegate DeserializeDelegate(SerializationInfo info, int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateSerializationHolder.DelegateEntry.NativeMethodInfoPtr_DeserializeDelegate_Public_Delegate_SerializationInfo_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr3) : null;
			}

			// Token: 0x060019C1 RID: 6593 RVA: 0x0009CC4C File Offset: 0x0009AE4C
			// Note: this type is marked as 'beforefieldinit'.
			static DelegateEntry()
			{
				Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateSerializationHolder>.NativeClassPtr, "DelegateEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr);
				DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, "type");
				DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, "assembly");
				DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, "target");
				DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_targetTypeAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, "targetTypeAssembly");
				DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_targetTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, "targetTypeName");
				DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_methodName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, "methodName");
				DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_delegateEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, "delegateEntry");
				DelegateSerializationHolder.DelegateEntry.NativeMethodInfoPtr__ctor_Public_Void_Delegate_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, 100667324);
				DelegateSerializationHolder.DelegateEntry.NativeMethodInfoPtr_DeserializeDelegate_Public_Delegate_SerializationInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateSerializationHolder.DelegateEntry>.NativeClassPtr, 100667325);
			}

			// Token: 0x060019C2 RID: 6594 RVA: 0x0000215C File Offset: 0x0000035C
			public DelegateEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004A1 RID: 1185
			// (get) Token: 0x060019C3 RID: 6595 RVA: 0x0009CD2C File Offset: 0x0009AF2C
			// (set) Token: 0x060019C4 RID: 6596 RVA: 0x0009CD55 File Offset: 0x0009AF55
			public unsafe string type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_type);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_type), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004A2 RID: 1186
			// (get) Token: 0x060019C5 RID: 6597 RVA: 0x0009CD7C File Offset: 0x0009AF7C
			// (set) Token: 0x060019C6 RID: 6598 RVA: 0x0009CDA5 File Offset: 0x0009AFA5
			public unsafe string assembly
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_assembly);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_assembly), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004A3 RID: 1187
			// (get) Token: 0x060019C7 RID: 6599 RVA: 0x0009CDCC File Offset: 0x0009AFCC
			// (set) Token: 0x060019C8 RID: 6600 RVA: 0x0009CE00 File Offset: 0x0009B000
			public unsafe Object target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_target);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A4 RID: 1188
			// (get) Token: 0x060019C9 RID: 6601 RVA: 0x0009CE28 File Offset: 0x0009B028
			// (set) Token: 0x060019CA RID: 6602 RVA: 0x0009CE51 File Offset: 0x0009B051
			public unsafe string targetTypeAssembly
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_targetTypeAssembly);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_targetTypeAssembly), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004A5 RID: 1189
			// (get) Token: 0x060019CB RID: 6603 RVA: 0x0009CE78 File Offset: 0x0009B078
			// (set) Token: 0x060019CC RID: 6604 RVA: 0x0009CEA1 File Offset: 0x0009B0A1
			public unsafe string targetTypeName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_targetTypeName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_targetTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004A6 RID: 1190
			// (get) Token: 0x060019CD RID: 6605 RVA: 0x0009CEC8 File Offset: 0x0009B0C8
			// (set) Token: 0x060019CE RID: 6606 RVA: 0x0009CEF1 File Offset: 0x0009B0F1
			public unsafe string methodName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_methodName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_methodName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170004A7 RID: 1191
			// (get) Token: 0x060019CF RID: 6607 RVA: 0x0009CF18 File Offset: 0x0009B118
			// (set) Token: 0x060019D0 RID: 6608 RVA: 0x0009CF4C File Offset: 0x0009B14C
			public unsafe DelegateSerializationHolder.DelegateEntry delegateEntry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_delegateEntry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DelegateSerializationHolder.DelegateEntry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateSerializationHolder.DelegateEntry.NativeFieldInfoPtr_delegateEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040017DD RID: 6109
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x040017DE RID: 6110
			private static readonly IntPtr NativeFieldInfoPtr_assembly;

			// Token: 0x040017DF RID: 6111
			private static readonly IntPtr NativeFieldInfoPtr_target;

			// Token: 0x040017E0 RID: 6112
			private static readonly IntPtr NativeFieldInfoPtr_targetTypeAssembly;

			// Token: 0x040017E1 RID: 6113
			private static readonly IntPtr NativeFieldInfoPtr_targetTypeName;

			// Token: 0x040017E2 RID: 6114
			private static readonly IntPtr NativeFieldInfoPtr_methodName;

			// Token: 0x040017E3 RID: 6115
			private static readonly IntPtr NativeFieldInfoPtr_delegateEntry;

			// Token: 0x040017E4 RID: 6116
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Delegate_String_0;

			// Token: 0x040017E5 RID: 6117
			private static readonly IntPtr NativeMethodInfoPtr_DeserializeDelegate_Public_Delegate_SerializationInfo_Int32_0;
		}
	}
}
